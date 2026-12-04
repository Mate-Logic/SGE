using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.SchoolArea;
using SGE.Shared;

namespace SGE.Services
{
    /// <summary>
    /// Plano del edificio: plantas, salones ubicados en ellas y computadoras de escritorio dentro de los salones.
    /// Las plantas no tienen medidas: el plano es el conjunto de salones, que se crean y acomodan desde el editor.
    /// Lo ve todo el personal; solo el equipo directivo lo modifica (se comprueba en cada operación).
    /// Medidas y posiciones en metros; la posición es la esquina superior izquierda.
    /// </summary>
    public interface IFloorPlanService
    {
        Task<List<FloorDto>> GetFloors();
        /// <summary>Todos los salones, ubicados o no, con sus medidas.</summary>
        Task<List<PlanAreaDto>> GetPlanAreas();
        /// <summary>Computadoras de escritorio que están en algún salón.</summary>
        Task<List<PlanDesktopDto>> GetPlanDesktops();

        /// <summary>Crea una planta o le cambia el nombre. Devuelve su Id.</summary>
        Task<(OperationResult Result, int? Id)> SaveFloor(FloorFormDto floor);
        /// <summary>Borra la planta; sus salones quedan sin ubicar.</summary>
        Task<OperationResult> DeleteFloor(int floorId);

        /// <summary>Crea un salón ya ubicado en una planta. Devuelve su Id.</summary>
        Task<(OperationResult Result, int? Id)> CreateArea(PlanAreaFormDto area);
        Task<OperationResult> RenameArea(int areaId, string name);
        /// <summary>Borra el salón (sus computadoras quedan sin salón).</summary>
        Task<OperationResult> DeleteArea(int areaId);

        /// <summary>
        /// Ubica o mueve un salón en una planta. Si no tenía medidas, toma unas por defecto.
        /// </summary>
        Task<OperationResult> PlaceArea(int areaId, int floorId, decimal x, decimal y);
        /// <summary>Cambia la posición (opcional) y las medidas de un salón: redimensionar o girar.</summary>
        Task<OperationResult> ReshapeArea(int areaId, decimal? x, decimal? y, decimal width, decimal length);
        /// <summary>Saca un salón del plano (conserva sus medidas).</summary>
        Task<OperationResult> UnplaceArea(int areaId);

        /// <summary>Acomoda una computadora dentro de su salón. Null en las dos: vuelve a la posición automática.</summary>
        Task<OperationResult> PlaceDesktop(int desktopId, decimal? x, decimal? y);
    }

    public class FloorPlanService(SGEDbContext context, IMapper mapper, AuthenticationStateProvider authenticationStateProvider)
        : IFloorPlanService
    {
        public const decimal MinAreaMeters = 0.5m;
        public const decimal MaxAreaMeters = 1000m;
        /// <summary>Hasta dónde puede ir un salón desde el origen del plano (en cualquier dirección).</summary>
        public const decimal MaxCoordinate = 5000m;
        /// <summary>Medidas que toma un salón sin medidas al ubicarlo.</summary>
        public const decimal DefaultWidth = 6m, DefaultLength = 5m;
        /// <summary>Tamaño con que se dibuja una computadora en el plano (igual que PlanDesktopViewModel.Size).</summary>
        public const decimal PlanDesktopSize = 0.6m;
        private const int MaxNameLength = 100;

        public Task<List<FloorDto>> GetFloors() =>
            context.Floors.AsNoTracking()
                .OrderBy(f => f.Order).ThenBy(f => f.Id)
                .ProjectToType<FloorDto>(mapper.Config)
                .ToListAsync();

        public Task<List<PlanAreaDto>> GetPlanAreas() =>
            context.Areas.AsNoTracking()
                .OrderBy(a => a.Name)
                .ProjectToType<PlanAreaDto>(mapper.Config)
                .ToListAsync();

        public Task<List<PlanDesktopDto>> GetPlanDesktops() =>
            context.Computers.OfType<Desktop>().AsNoTracking()
                .Where(d => d.LocationId != null)
                .OrderBy(d => d.DeviceName)
                .ProjectToType<PlanDesktopDto>(mapper.Config)
                .ToListAsync();

        // ===== Plantas =====

        public async Task<(OperationResult Result, int? Id)> SaveFloor(FloorFormDto dto)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return (denied, null);
            if (CheckName(dto.Name, "la planta") is { } invalid)
                return (invalid, null);

            var name = dto.Name!.Trim();
            if (await context.Floors.AnyAsync(f => f.Name == name && f.Id != dto.Id))
                return (OperationResult.Fail("Ya hay una planta con ese nombre."), null);

            Floor? floor;
            if (dto.Id == 0)
            {
                floor = mapper.Map<Floor>(dto);
                // Las nuevas van al final
                floor.Order = (await context.Floors.MaxAsync(f => (int?)f.Order) ?? -1) + 1;
                context.Floors.Add(floor);
            }
            else
            {
                floor = await context.Floors.FindAsync(dto.Id);
                if (floor is null)
                    return (OperationResult.Fail("No se encontró la planta."), null);
            }
            floor.Name = name;

            await context.SaveChangesAsync();
            return (OperationResult.Ok(), floor.Id);
        }

        public async Task<OperationResult> DeleteFloor(int floorId)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;

            // Los salones de la planta quedan sin ubicar (sin posición vieja que confunda si se vuelven a ubicar)
            await context.Areas
                .Where(a => a.FloorId == floorId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(a => a.FloorId, (int?)null)
                    .SetProperty(a => a.PlanX, (decimal?)null)
                    .SetProperty(a => a.PlanY, (decimal?)null));

            var deleted = await context.Floors.Where(f => f.Id == floorId).ExecuteDeleteAsync();
            return deleted > 0 ? OperationResult.Ok() : OperationResult.Fail("No se encontró la planta.");
        }

        // ===== Salones =====

        public async Task<(OperationResult Result, int? Id)> CreateArea(PlanAreaFormDto dto)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return (denied, null);
            if (CheckName(dto.Name, "el salón") is { } invalid)
                return (invalid, null);
            if (CheckSize(dto.Width, dto.Length) is { } badSize)
                return (badSize, null);

            var floorName = await context.Floors.AsNoTracking()
                .Where(f => f.Id == dto.FloorId)
                .Select(f => f.Name)
                .SingleOrDefaultAsync();
            if (floorName is null)
                return (OperationResult.Fail("No se encontró la planta."), null);

            var area = mapper.Map<Area>(dto);
            area.Name = dto.Name!.Trim();
            // La ubicación (texto) es obligatoria: arranca con el nombre de la planta y se puede detallar en Salones
            area.Location = floorName;
            area.AreaType = TypeArea.Common;
            area.PlanX = Coordinate(dto.PlanX);
            area.PlanY = Coordinate(dto.PlanY);

            context.Areas.Add(area);
            await context.SaveChangesAsync();
            return (OperationResult.Ok(), area.Id);
        }

        public async Task<OperationResult> RenameArea(int areaId, string name)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;
            if (CheckName(name, "el salón") is { } invalid)
                return invalid;

            var trimmed = name.Trim();
            var updated = await context.Areas
                .Where(a => a.Id == areaId)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.Name, trimmed));
            return updated > 0 ? OperationResult.Ok() : OperationResult.Fail("No se encontró el salón.");
        }

        public async Task<OperationResult> DeleteArea(int areaId)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;

            var area = await context.Areas.FindAsync(areaId);
            if (area is null)
                return OperationResult.Fail("No se encontró el salón.");

            // Igual que en Salones: las computadoras quedan sin salón (SetNull) y la foto se borra con él
            context.Areas.Remove(area);
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return OperationResult.Fail("No se pudo eliminar el salón: tiene datos asociados.");
            }
            return OperationResult.Ok();
        }

        public async Task<OperationResult> PlaceArea(int areaId, int floorId, decimal x, decimal y)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;

            var area = await context.Areas.FindAsync(areaId);
            if (area is null)
                return OperationResult.Fail("No se encontró el salón.");
            if (!await context.Floors.AnyAsync(f => f.Id == floorId))
                return OperationResult.Fail("No se encontró la planta.");

            area.Width ??= DefaultWidth;
            area.Length ??= DefaultLength;
            area.FloorId = floorId;
            area.PlanX = Coordinate(x);
            area.PlanY = Coordinate(y);
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> ReshapeArea(int areaId, decimal? x, decimal? y, decimal width, decimal length)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;
            if (CheckSize(width, length) is { } badSize)
                return badSize;

            var area = await context.Areas.FindAsync(areaId);
            if (area is null)
                return OperationResult.Fail("No se encontró el salón.");

            area.Width = Math.Round(width, 2);
            area.Length = Math.Round(length, 2);
            if (area.FloorId is not null)
            {
                if (x is { } newX) area.PlanX = Coordinate(newX);
                if (y is { } newY) area.PlanY = Coordinate(newY);
            }
            await context.SaveChangesAsync();
            await ResetDesktopsOutside(context, areaId, area.Width.Value, area.Length.Value);
            return OperationResult.Ok();
        }

        public async Task<OperationResult> UnplaceArea(int areaId)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;

            var updated = await context.Areas
                .Where(a => a.Id == areaId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(a => a.FloorId, (int?)null)
                    .SetProperty(a => a.PlanX, (decimal?)null)
                    .SetProperty(a => a.PlanY, (decimal?)null));
            return updated > 0 ? OperationResult.Ok() : OperationResult.Fail("No se encontró el salón.");
        }

        // ===== Computadoras =====

        public async Task<OperationResult> PlaceDesktop(int desktopId, decimal? x, decimal? y)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;

            var desktop = await context.Computers.OfType<Desktop>()
                .Include(d => d.Location)
                .SingleOrDefaultAsync(d => d.Id == desktopId);
            if (desktop is null)
                return OperationResult.Fail("No se encontró la computadora.");

            if (x is null || y is null)
            {
                desktop.PlanX = null;
                desktop.PlanY = null;
            }
            else
            {
                if (desktop.Location is not { Width: { } width, Length: { } length })
                    return OperationResult.Fail("La computadora no está en un salón con medidas.");

                desktop.PlanX = Math.Round(Math.Clamp(x.Value, 0, Math.Max(0, width - PlanDesktopSize)), 2);
                desktop.PlanY = Math.Round(Math.Clamp(y.Value, 0, Math.Max(0, length - PlanDesktopSize)), 2);
            }
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        /// <summary>
        /// Las computadoras que quedan fuera del salón después de achicarlo vuelven a la posición automática.
        /// La usa también AreaService al editar las medidas desde el formulario del salón.
        /// </summary>
        public static Task ResetDesktopsOutside(SGEDbContext context, int areaId, decimal width, decimal length) =>
            context.Computers.OfType<Desktop>()
                .Where(d => d.LocationId == areaId
                    && (d.PlanX + PlanDesktopSize > width || d.PlanY + PlanDesktopSize > length))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(d => d.PlanX, (decimal?)null)
                    .SetProperty(d => d.PlanY, (decimal?)null));

        // ===== Comprobaciones =====

        private async Task<OperationResult?> DenyIfNotDirectivo()
        {
            var user = (await authenticationStateProvider.GetAuthenticationStateAsync()).User;
            return user.IsInRole(AppRoles.Directivo)
                ? null
                : OperationResult.Fail("Solo el equipo directivo puede modificar el plano.");
        }

        private static OperationResult? CheckName(string? name, string what)
        {
            if (string.IsNullOrWhiteSpace(name))
                return OperationResult.Fail($"Escribí el nombre de {what}.");
            if (name.Trim().Length > MaxNameLength)
                return OperationResult.Fail($"El nombre no puede superar los {MaxNameLength} caracteres.");
            return null;
        }

        private static OperationResult? CheckSize(decimal width, decimal length) =>
            width < MinAreaMeters || length < MinAreaMeters || width > MaxAreaMeters || length > MaxAreaMeters
                ? OperationResult.Fail($"Las medidas del salón tienen que estar entre {MinAreaMeters:0.0} y {MaxAreaMeters:0} metros.")
                : null;

        /// <summary>Posición dentro del rango permitido, redondeada a centímetros.</summary>
        private static decimal Coordinate(decimal value) =>
            Math.Round(Math.Clamp(value, -MaxCoordinate, MaxCoordinate), 2);
    }
}
