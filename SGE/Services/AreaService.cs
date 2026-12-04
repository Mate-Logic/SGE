using Mapster;
using MapsterMapper;
using SGE.Data.Models.SchoolArea;
using SGE.Data.Models.Categories;
using SGE.Data;
using Microsoft.EntityFrameworkCore;
using SGE.Data.DTOs;
using SGE.Data.Enums;

namespace SGE.Services
{
    public interface IAreaService
    {
        Task<AreaDetailsDto> GetAreaDetails(int ID);
        Task<AreaFormDto> GetAreaForm(int ID);
        /// <summary>Guarda un salón nuevo. Devuelve su Id, o null si no se pudo guardar.</summary>
        Task<int?> SaveArea(AreaFormDto area);
        Task EditArea(AreaFormDto area);
        Task DelArea(int ID);
        Task<List<AreaDto>> GetListAreas();
    }

    public class AreaService : IAreaService
    {
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;
        private readonly ICategoryService _categoryService;

        public AreaService(SGEDbContext context, IMapper mapper, ICategoryService categoryService)
        {
            _context = context;
            _mapper = mapper;
            _categoryService = categoryService;
        }

        public async Task<int?> SaveArea(AreaFormDto save)
        {
            if (HasPartialDimensions(save))
                return null;

            try
            {
                // El mapeo está en Data/Mapping/AreaMapping
                Area area = _mapper.Map<Area>(save);
                area.Category = await GetOrCreateCategory(save.Category);

                _context.Areas.Add(area);
                await _context.SaveChangesAsync();
                return area.Id;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public async Task DelArea(int ID)
        {
            Area? area = await _context.Areas.FindAsync(ID);
            if (area == null)
                throw new InvalidOperationException("No se encontró el salón.");

            _context.Areas.Remove(area);
            await _context.SaveChangesAsync();
        }

        public async Task EditArea(AreaFormDto newArea)
        {
            Area? area = await _context.Areas.FindAsync(newArea.Id);
            if (area == null)
                throw new InvalidOperationException("No se encontró el Area.");
            if (HasPartialDimensions(newArea))
                throw new InvalidOperationException("Hay que cargar el ancho y el largo del salón, o ninguno de los dos.");
            try
            {
                // Copia nombre, ubicación, tipo, medidas y orientación (el Id no se toca)
                _mapper.Map(newArea, area);

                // Sin categoría en el formulario se conserva la que tenía
                if (await GetOrCreateCategory(newArea.Category) is { } category)
                    area.Category = category;

                await KeepInsideFloor(area);
                await _context.SaveChangesAsync();

                if (area.Width is { } width && area.Length is { } length)
                    await FloorPlanService.ResetDesktopsOutside(_context, area.Id, width, length);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                throw new InvalidOperationException("Error inesperado al editar el Area.");
            }
        }

        public async Task<AreaDetailsDto> GetAreaDetails(int ID)
        {
            // El mapeo (Data/Mapping/AreaMapping) se traduce a la consulta: categoría y orientación solo por nombre
            return await _context.Areas.AsNoTracking()
                .Where(a => a.Id == ID)
                .ProjectToType<AreaDetailsDto>(_mapper.Config)
                .SingleOrDefaultAsync()
                ?? throw new InvalidOperationException("No se encontró el salón.");
        }

        public async Task<AreaFormDto> GetAreaForm(int ID)
        {
            return await _context.Areas.AsNoTracking()
                .Where(a => a.Id == ID)
                .ProjectToType<AreaFormDto>(_mapper.Config)
                .SingleOrDefaultAsync()
                ?? throw new InvalidOperationException("No se encontró el salón.");
        }

        public async Task<List<AreaDto>> GetListAreas()
        {
            // El mapeo (Data/Mapping/AreaMapping) se traduce a la consulta: trae categoría e imagen
            return await _context.Areas.AsNoTracking()
                .ProjectToType<AreaDto>(_mapper.Config)
                .ToListAsync();
        }

        /// <summary>
        /// Después de cambiar las medidas, el salón tiene que seguir entrando en su planta del plano:
        /// si se sale por el borde se corre hacia adentro, y si ya no entra (o se borraron las medidas)
        /// queda sin ubicar.
        /// </summary>
        private async Task KeepInsideFloor(Area area)
        {
            if (area.FloorId is not { } floorId)
                return;

            var floor = await _context.Floors.AsNoTracking()
                .Where(f => f.Id == floorId)
                .Select(f => new { f.Width, f.Length })
                .SingleOrDefaultAsync();

            if (floor is null || area.Width is not { } width || area.Length is not { } length
                || width > floor.Width || length > floor.Length)
            {
                area.FloorId = null;
                area.PlanX = null;
                area.PlanY = null;
                return;
            }

            area.PlanX = Math.Clamp(area.PlanX ?? 0, 0, floor.Width - width);
            area.PlanY = Math.Clamp(area.PlanY ?? 0, 0, floor.Length - length);
        }

        /// <summary>
        /// Las medidas se cargan juntas: el ancho sin el largo (o al revés) no forma un rectángulo.
        /// </summary>
        private static bool HasPartialDimensions(AreaFormDto area) => area.Width.HasValue != area.Length.HasValue;

        /// <summary>
        /// Categoría de salón con ese nombre; si no existe, la crea. Null si no hay nombre o no es válido.
        /// </summary>
        private async Task<AreaCategory?> GetOrCreateCategory(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            int? categoryId = await _categoryService.SaveCategory(TypeCategory.AreaCategory, name);
            if (categoryId is null)
                return null;

            // Si el nombre ya existe como categoría de objetos, no se usa
            return await _context.Categories
                .OfType<AreaCategory>()
                .FirstOrDefaultAsync(c => c.Id == categoryId);
        }
    }
}
