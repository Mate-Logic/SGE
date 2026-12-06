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
    /// Las plantas no tienen medidas: el plano es el conjunto de salones. El editor trabaja en memoria y guarda
    /// los cambios de a tandas con <see cref="SavePlan"/> (guardado automático).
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

        /// <summary>
        /// Guarda juntos los cambios del editor (todo o nada). Devuelve, para cada salón nuevo, su Id
        /// temporal (negativo) y el Id con que quedó guardado.
        /// </summary>
        Task<(OperationResult Result, Dictionary<int, int> CreatedIds)> SavePlan(PlanChangesDto changes);
    }

    public class FloorPlanService(SGEDbContext context, IMapper mapper, AuthenticationStateProvider authenticationStateProvider)
        : IFloorPlanService
    {
        public const decimal MinAreaMeters = 0.5m;
        public const decimal MaxAreaMeters = 1000m;
        /// <summary>Hasta dónde puede ir un salón desde el origen del plano (en cualquier dirección).</summary>
        public const decimal MaxCoordinate = 5000m;
        /// <summary>Medidas que toma un salón sin medidas al ubicarlo, o uno nuevo.</summary>
        public const decimal DefaultWidth = 6m, DefaultLength = 5m;
        /// <summary>Tamaño con que se dibuja una computadora en el plano (igual que PlanDesktopViewModel.Size).</summary>
        public const decimal PlanDesktopSize = 0.6m;
        public const int MaxNameLength = 100;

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

        // ===== Cambios del editor =====

        public async Task<(OperationResult Result, Dictionary<int, int> CreatedIds)> SavePlan(PlanChangesDto changes)
        {
            var created = new Dictionary<int, int>();
            if (await DenyIfNotDirectivo() is { } denied)
                return (denied, created);

            if (await context.Divisions.AnyAsync(d =>
                d.AreaId != null && changes.DeletedAreaIds.Contains(d.AreaId.Value)))
                return (OperationResult.Fail("No se pueden eliminar salones asignados a divisiones."), created);

            // Plantas que se usan, con su nombre (para la ubicación en texto de los salones nuevos)
            var floorIds = changes.Areas.Where(a => a.FloorId != null).Select(a => a.FloorId!.Value).Distinct().ToList();
            var floorNames = await context.Floors.AsNoTracking()
                .Where(f => floorIds.Contains(f.Id))
                .ToDictionaryAsync(f => f.Id, f => f.Name);

            foreach (var area in changes.Areas)
            {
                if (CheckArea(area, floorNames) is { } invalid)
                    return (invalid, created);
            }

            await using var transaction = await context.Database.BeginTransactionAsync();

            // Salones nuevos (Id temporal negativo)
            var newAreas = new List<(int TempId, Area Entity)>();
            foreach (var dto in changes.Areas.Where(a => a.Id < 0))
            {
                var area = new Area
                {
                    // La ubicación (texto) es obligatoria: arranca con el nombre de la planta y se detalla en Salones
                    Location = dto.FloorId is { } floorId ? floorNames[floorId] : "Sin especificar",
                    AreaType = TypeArea.Common
                };
                Apply(area, dto);
                context.Areas.Add(area);
                newAreas.Add((dto.Id, area));
            }

            // Salones guardados que cambiaron. Si alguien los borró mientras tanto, se ignoran.
            var changedIds = changes.Areas.Where(a => a.Id > 0).Select(a => a.Id).ToList();
            var existing = await context.Areas
                .Where(a => changedIds.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id);
            foreach (var dto in changes.Areas.Where(a => a.Id > 0))
            {
                if (existing.TryGetValue(dto.Id, out var area))
                    Apply(area, dto);
            }

            // Salones eliminados (las computadoras quedan sin salón y la foto se borra con él)
            var deleted = await context.Areas
                .Where(a => changes.DeletedAreaIds.Contains(a.Id))
                .ToListAsync();
            context.Areas.RemoveRange(deleted);

            // Computadoras acomodadas dentro de su salón
            var desktopIds = changes.Desktops.Select(d => d.Id).ToList();
            var desktops = await context.Computers.OfType<Desktop>()
                .Include(d => d.Location)
                .Where(d => desktopIds.Contains(d.Id))
                .ToDictionaryAsync(d => d.Id);
            foreach (var dto in changes.Desktops)
            {
                if (!desktops.TryGetValue(dto.Id, out var desktop))
                    continue;
                if (dto.PlanX is { } x && dto.PlanY is { } y && desktop.Location is { Width: { } width, Length: { } length })
                {
                    desktop.PlanX = Math.Round(Math.Clamp(x, 0, Math.Max(0, width - PlanDesktopSize)), 2);
                    desktop.PlanY = Math.Round(Math.Clamp(y, 0, Math.Max(0, length - PlanDesktopSize)), 2);
                }
                else
                {
                    desktop.PlanX = null;
                    desktop.PlanY = null;
                }
            }

            try
            {
                await context.SaveChangesAsync();

                // Si un salón se achicó, sus computadoras que quedaron afuera vuelven a la posición automática
                foreach (var area in existing.Values.Where(a => a.Width != null && a.Length != null))
                    await ResetDesktopsOutside(context, area.Id, area.Width!.Value, area.Length!.Value);

                if (deleted.Count > 0)
                    await CategoryService.DeleteUnusedAreaCategoriesAsync(context);

                await transaction.CommitAsync();
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();
                context.ChangeTracker.Clear();
                return (OperationResult.Fail("No se pudieron guardar los cambios del plano."), new());
            }

            foreach (var (tempId, entity) in newAreas)
                created[tempId] = entity.Id;
            return (OperationResult.Ok(), created);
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

        /// <summary>Copia el estado del editor sobre el salón (nombre, planta, posición y medidas).</summary>
        private static void Apply(Area area, PlanAreaChangeDto dto)
        {
            area.Name = dto.Name.Trim();
            area.Width = dto.Width is { } width ? Math.Round(width, 2) : null;
            area.Length = dto.Length is { } length ? Math.Round(length, 2) : null;

            // Sin planta (o sin posición) queda sin ubicar
            if (dto.FloorId is { } floorId && dto.PlanX is { } x && dto.PlanY is { } y)
            {
                area.FloorId = floorId;
                area.PlanX = Coordinate(x);
                area.PlanY = Coordinate(y);
            }
            else
            {
                area.FloorId = null;
                area.PlanX = null;
                area.PlanY = null;
            }
        }

        // ===== Comprobaciones =====

        private async Task<OperationResult?> DenyIfNotDirectivo()
        {
            var user = (await authenticationStateProvider.GetAuthenticationStateAsync()).User;
            return user.IsInRole(AppRoles.Directivo)
                ? null
                : OperationResult.Fail("Solo el equipo directivo puede modificar el plano.");
        }

        private static OperationResult? CheckArea(PlanAreaChangeDto area, Dictionary<int, string> floors)
        {
            if (CheckName(area.Name, "cada salón") is { } invalid)
                return invalid;
            if (area.Width.HasValue != area.Length.HasValue)
                return OperationResult.Fail($"«{area.Name}»: falta el ancho o el largo.");
            if (area.Width is { } width && area.Length is { } length
                && (width < MinAreaMeters || length < MinAreaMeters || width > MaxAreaMeters || length > MaxAreaMeters))
                return OperationResult.Fail($"«{area.Name}»: las medidas tienen que estar entre {MinAreaMeters:0.0} y {MaxAreaMeters:0} metros.");
            if (area.FloorId is { } floorId)
            {
                if (!floors.ContainsKey(floorId))
                    return OperationResult.Fail($"«{area.Name}»: la planta ya no existe.");
                if (area.Width is null)
                    return OperationResult.Fail($"«{area.Name}»: para ubicarlo en el plano necesita ancho y largo.");
            }
            return null;
        }

        private static OperationResult? CheckName(string? name, string what)
        {
            if (string.IsNullOrWhiteSpace(name))
                return OperationResult.Fail($"Escribí el nombre de {what}.");
            if (name.Trim().Length > MaxNameLength)
                return OperationResult.Fail($"El nombre no puede superar los {MaxNameLength} caracteres.");
            return null;
        }

        /// <summary>Posición dentro del rango permitido, redondeada a centímetros.</summary>
        private static decimal Coordinate(decimal value) =>
            Math.Round(Math.Clamp(value, -MaxCoordinate, MaxCoordinate), 2);
    }
}
