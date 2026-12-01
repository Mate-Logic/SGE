using Mapster;
using MapsterMapper;
using SGE.Data.Models.SchoolArea;
using SGE.Data.Models.Categories;
using SGE.Data;
using Microsoft.EntityFrameworkCore;
using SGE.Data.ViewModels;
using SGE.Data.Enums;
using System.Runtime.Intrinsics.Arm;
using SGE.Data.Models.Images;
using SGE.Data.Models.PhysicalObjects;
using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace SGE.Services
{
    public interface IAreaService
    {
        Task<Area?> GetArea(int ID);
        Task<Area?> SaveArea(Area area);
        Task<Area?> EditArea(Area newArea);
        Task DelArea(int ID);
        Task<List<AreaViewModel>> GetListAreas();
    }

    public class AreaService : IAreaService
    {
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;

        public AreaService(SGEDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Area?> SaveArea(Area save)
        {
            try
            {
                if (save.Category != null){
                    AreaCategory? category = await _context.Categories
                        .OfType<AreaCategory>()
                        .FirstOrDefaultAsync(v => v.Id == save.Category.Id)
                        ?? throw new InvalidOperationException("No se encontró la categoría.");

                    category.Areas ??= new();

                    category.Areas.Add(save);
                    save.Category = category;
                }
                _context.Areas.Add(save);
                await _context.SaveChangesAsync();

                return _context.Areas.Where(a => a == save).SingleOrDefault();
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
        public async Task<Area?> EditArea(Area newArea)
        {
            Area? area = await _context.Areas.FindAsync(newArea.Id);
            if (area == null)
                throw new InvalidOperationException("No se encontró el Area.");
            try
            {
                area.Name = newArea.Name;
                area.Location = newArea.Location;
                area.AreaType = newArea.AreaType;
                area.OrientationId = newArea.OrientationId;

                if (newArea.Category != null){
                    AreaCategory? category = await _context.Categories
                        .OfType<AreaCategory>()
                        .FirstOrDefaultAsync(v => v.Id == newArea.Category.Id)
                        ?? throw new InvalidOperationException("No se encontró la categoría.");

                    category.Areas ??= new();

                    category.Areas.Add(area);
                    area.Category = category;
                }

                await _context.SaveChangesAsync();
                return area;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                throw new InvalidOperationException("Error inesperado al editar el Area.");
            }
        }
        public async Task<Area?> GetArea(int ID)
        {
            Area? area = await _context.Areas.Include(a => a.Category).Include(a => a.Orientation).Where(a => a.Id == ID).SingleOrDefaultAsync();

            if (area == null)
                throw new InvalidOperationException("No se encontró el salón.");

            return area;
        }
        public async Task<List<AreaViewModel>> GetListAreas()
        {
            // El mapeo (Data/Mapping/AreaMapping) se traduce a la consulta: trae categoría e imagen
            return await _context.Areas.AsNoTracking()
                .ProjectToType<AreaViewModel>(_mapper.Config)
                .ToListAsync();
        }
    }
}