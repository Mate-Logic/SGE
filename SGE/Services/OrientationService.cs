using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.Models;
using SGE.Data.Models.Personal;

namespace SGE.Services
{
    public record OrientationListItem(int Id, string Name, bool IsActive, int AreaCount, int StudentCount, int EmatpCount, int ItemCount)
    {
        public bool InUse => AreaCount + StudentCount + EmatpCount + ItemCount > 0;
    }

    public record OperationResult(bool Succeeded, string? Error = null)
    {
        public static OperationResult Ok() => new(true);
        public static OperationResult Fail(string error) => new(false, error);
    }

    public interface IOrientationService
    {
        /// <summary>Orientaciones activas, para elegir en formularios.</summary>
        Task<List<Orientation>> GetActiveAsync();
        /// <summary>Todas las orientaciones con su uso, para la pantalla de administración.</summary>
        Task<List<OrientationListItem>> GetAllAsync();
        Task<OperationResult> CreateAsync(string name);
        Task<OperationResult> RenameAsync(int id, string name);
        Task<OperationResult> SetActiveAsync(int id, bool active);
        Task<OperationResult> DeleteAsync(int id);
    }

    public class OrientationService(SGEDbContext context) : IOrientationService
    {
        private const int MaxNameLength = 100;

        public Task<List<Orientation>> GetActiveAsync() =>
            context.Orientations.AsNoTracking()
                .Where(o => o.IsActive)
                .OrderBy(o => o.Name)
                .ToListAsync();

        public async Task<List<OrientationListItem>> GetAllAsync()
        {
            var areaCounts = await context.Areas.AsNoTracking()
                .Where(a => a.OrientationId != null)
                .GroupBy(a => a.OrientationId!.Value)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count);

            var studentCounts = await context.People.OfType<Student>().AsNoTracking()
                .Where(s => s.OrientationId != null)
                .GroupBy(s => s.OrientationId!.Value)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count);

            var ematpCounts = await context.People.OfType<EMATP>().AsNoTracking()
                .Where(e => e.OrientationId != null)
                .GroupBy(e => e.OrientationId!.Value)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count);

            var itemCounts = await context.Items.AsNoTracking()
                .Where(i => i.OrientationId != null)
                .GroupBy(i => i.OrientationId!.Value)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count);

            var orientations = await context.Orientations.AsNoTracking().OrderBy(o => o.Name).ToListAsync();
            return orientations.Select(o => new OrientationListItem(
                o.Id,
                o.Name,
                o.IsActive,
                areaCounts.GetValueOrDefault(o.Id),
                studentCounts.GetValueOrDefault(o.Id),
                ematpCounts.GetValueOrDefault(o.Id),
                itemCounts.GetValueOrDefault(o.Id))).ToList();
        }

        public async Task<OperationResult> CreateAsync(string name)
        {
            var clean = Clean(name);
            if (Validate(clean) is { } invalid) return invalid;
            if (await NameExistsAsync(clean, exceptId: null))
                return OperationResult.Fail($"Ya existe la orientación «{clean}».");

            context.Orientations.Add(new Orientation { Name = clean });
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> RenameAsync(int id, string name)
        {
            var clean = Clean(name);
            if (Validate(clean) is { } invalid) return invalid;

            var orientation = await context.Orientations.FindAsync(id);
            if (orientation is null) return OperationResult.Fail("La orientación ya no existe.");
            if (await NameExistsAsync(clean, exceptId: id))
                return OperationResult.Fail($"Ya existe la orientación «{clean}».");

            orientation.Name = clean;
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> SetActiveAsync(int id, bool active)
        {
            var orientation = await context.Orientations.FindAsync(id);
            if (orientation is null) return OperationResult.Fail("La orientación ya no existe.");

            orientation.IsActive = active;
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var orientation = await context.Orientations.FindAsync(id);
            if (orientation is null) return OperationResult.Fail("La orientación ya no existe.");

            var inUse = await context.Areas.AnyAsync(a => a.OrientationId == id)
                || await context.People.OfType<Student>().AnyAsync(s => s.OrientationId == id)
                || await context.People.OfType<EMATP>().AnyAsync(e => e.OrientationId == id)
                || await context.Items.AnyAsync(i => i.OrientationId == id);
            if (inUse)
                return OperationResult.Fail("La orientación está asignada a salones, estudiantes, EMATP o ítems del depósito. Desactivala en lugar de eliminarla.");

            context.Orientations.Remove(orientation);
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        private static string Clean(string? name) => (name ?? string.Empty).Trim();

        private static OperationResult? Validate(string name)
        {
            if (name.Length == 0) return OperationResult.Fail("Ingresá el nombre de la orientación.");
            if (name.Length > MaxNameLength) return OperationResult.Fail($"El nombre puede tener hasta {MaxNameLength} caracteres.");
            return null;
        }

        private Task<bool> NameExistsAsync(string name, int? exceptId) =>
            context.Orientations.AnyAsync(o => o.Name == name && (exceptId == null || o.Id != exceptId));
    }
}
