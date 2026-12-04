using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.SchoolArea;
using SGE.Shared;

namespace SGE.Services
{
    /// <summary>
    /// Plano del edificio: plantas, salones ubicados en ellas y computadoras de escritorio dentro de los salones.
    /// Lo ve todo el personal; solo el equipo directivo lo modifica (se comprueba en cada operación).
    /// Todas las medidas y posiciones son en metros; las posiciones son la esquina superior izquierda.
    /// </summary>
    public interface IFloorPlanService
    {
        Task<List<FloorDto>> GetFloors();
        /// <summary>Todos los salones, ubicados o no, con sus medidas.</summary>
        Task<List<PlanAreaDto>> GetPlanAreas();
        /// <summary>Computadoras de escritorio que están en algún salón.</summary>
        Task<List<PlanDesktopDto>> GetPlanDesktops();

        Task<OperationResult> SaveFloor(FloorFormDto floor);
        /// <summary>Borra la planta; sus salones quedan sin ubicar.</summary>
        Task<OperationResult> DeleteFloor(int floorId);

        /// <summary>Ubica (o mueve) un salón en una planta. La posición se ajusta para que entre en la planta.</summary>
        Task<OperationResult> PlaceArea(int areaId, int floorId, decimal x, decimal y);
        /// <summary>Saca un salón del plano (conserva sus medidas).</summary>
        Task<OperationResult> UnplaceArea(int areaId);
        /// <summary>Cambia las medidas de un salón (por ejemplo, para girarlo). Si está ubicado, tiene que seguir entrando en la planta.</summary>
        Task<OperationResult> ResizeArea(int areaId, decimal width, decimal length);

        /// <summary>Acomoda una computadora dentro de su salón. Null en las dos: vuelve a la posición automática.</summary>
        Task<OperationResult> PlaceDesktop(int desktopId, decimal? x, decimal? y);
    }

    public class FloorPlanService(SGEDbContext context, IMapper mapper, AuthenticationStateProvider authenticationStateProvider)
        : IFloorPlanService
    {
        public const decimal MinAreaMeters = 0.5m;
        public const decimal MinFloorMeters = 1m;
        public const decimal MaxMeters = 1000m;
        private const int MaxNameLength = 100;

        public Task<List<FloorDto>> GetFloors() =>
            context.Floors.AsNoTracking()
                .OrderBy(f => f.Order).ThenBy(f => f.Name)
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

        public async Task<OperationResult> SaveFloor(FloorFormDto dto)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;

            var name = dto.Name?.Trim();
            if (string.IsNullOrEmpty(name))
                return OperationResult.Fail("Escribí el nombre de la planta.");
            if (name.Length > MaxNameLength)
                return OperationResult.Fail($"El nombre no puede superar los {MaxNameLength} caracteres.");
            if (!InRange(dto.Width, MinFloorMeters) || !InRange(dto.Length, MinFloorMeters))
                return OperationResult.Fail($"Las medidas de la planta tienen que estar entre {MinFloorMeters:0.##} y {MaxMeters:0} metros.");
            if (await context.Floors.AnyAsync(f => f.Name == name && f.Id != dto.Id))
                return OperationResult.Fail("Ya hay una planta con ese nombre.");

            Floor floor;
            if (dto.Id == 0)
            {
                floor = mapper.Map<Floor>(dto);
                context.Floors.Add(floor);
            }
            else
            {
                floor = await context.Floors.FindAsync(dto.Id)
                    ?? throw new InvalidOperationException("No se encontró la planta.");

                // Achicar la planta no puede dejar salones afuera
                var outside = await context.Areas.AsNoTracking()
                    .Where(a => a.FloorId == dto.Id
                        && (a.PlanX + a.Width > dto.Width || a.PlanY + a.Length > dto.Length))
                    .Select(a => a.Name)
                    .ToListAsync();
                if (outside.Count > 0)
                    return OperationResult.Fail($"Con esas medidas quedarían fuera de la planta: {string.Join(", ", outside)}. Movelos antes de achicarla.");

                mapper.Map(dto, floor);
            }
            floor.Name = name;

            await context.SaveChangesAsync();
            return OperationResult.Ok();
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

        public async Task<OperationResult> PlaceArea(int areaId, int floorId, decimal x, decimal y)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;

            var area = await context.Areas.FindAsync(areaId);
            if (area is null)
                return OperationResult.Fail("No se encontró el salón.");
            if (area.Width is not { } width || area.Length is not { } length)
                return OperationResult.Fail("Cargá el ancho y el largo del salón antes de ubicarlo en el plano.");

            var floor = await context.Floors.AsNoTracking()
                .Where(f => f.Id == floorId)
                .Select(f => new { f.Width, f.Length })
                .SingleOrDefaultAsync();
            if (floor is null)
                return OperationResult.Fail("No se encontró la planta.");
            if (width > floor.Width || length > floor.Length)
                return OperationResult.Fail("El salón es más grande que la planta.");

            area.FloorId = floorId;
            area.PlanX = Clamp(x, floor.Width - width);
            area.PlanY = Clamp(y, floor.Length - length);
            await context.SaveChangesAsync();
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

        public async Task<OperationResult> ResizeArea(int areaId, decimal width, decimal length)
        {
            if (await DenyIfNotDirectivo() is { } denied)
                return denied;
            if (!InRange(width, MinAreaMeters) || !InRange(length, MinAreaMeters))
                return OperationResult.Fail($"Las medidas del salón tienen que estar entre {MinAreaMeters:0.0} y {MaxMeters:0} metros.");

            var area = await context.Areas.FindAsync(areaId);
            if (area is null)
                return OperationResult.Fail("No se encontró el salón.");

            if (area.FloorId is { } floorId)
            {
                var floor = await context.Floors.AsNoTracking()
                    .Where(f => f.Id == floorId)
                    .Select(f => new { f.Width, f.Length })
                    .SingleAsync();
                if (width > floor.Width || length > floor.Length)
                    return OperationResult.Fail("Con esas medidas el salón no entra en la planta.");

                // Si se sale por el borde, se corre hacia adentro
                area.PlanX = Clamp(area.PlanX ?? 0, floor.Width - width);
                area.PlanY = Clamp(area.PlanY ?? 0, floor.Length - length);
            }

            area.Width = width;
            area.Length = length;
            await context.SaveChangesAsync();
            await ResetDesktopsOutside(areaId, width, length);
            return OperationResult.Ok();
        }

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

                desktop.PlanX = Clamp(x.Value, width - PlanDesktopSize);
                desktop.PlanY = Clamp(y.Value, length - PlanDesktopSize);
            }
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        /// <summary>Tamaño con que se dibuja una computadora en el plano (igual que PlanDesktopViewModel.Size).</summary>
        public const decimal PlanDesktopSize = 0.6m;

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

        private Task ResetDesktopsOutside(int areaId, decimal width, decimal length) =>
            ResetDesktopsOutside(context, areaId, width, length);

        private async Task<OperationResult?> DenyIfNotDirectivo()
        {
            var user = (await authenticationStateProvider.GetAuthenticationStateAsync()).User;
            return user.IsInRole(AppRoles.Directivo)
                ? null
                : OperationResult.Fail("Solo el equipo directivo puede modificar el plano.");
        }

        private static bool InRange(decimal value, decimal min) => value >= min && value <= MaxMeters;

        /// <summary>Entre 0 y el máximo, redondeado a centímetros.</summary>
        private static decimal Clamp(decimal value, decimal max) =>
            Math.Round(Math.Clamp(value, 0, Math.Max(0, max)), 2);
    }
}
