using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.Enums;
using SGE.Data.Models.Categories;

namespace SGE.Services
{
    public interface ICategoryService
    {
        Task<List<string>> GetListCategories(TypeCategory typeCategory);
        /// <summary>
        /// Busca la categoría con ese nombre (sin distinguir espacios ni mayúsculas) o la crea.
        /// Devuelve su Id, o null si el nombre no es válido.
        /// </summary>
        Task<int?> SaveCategory(TypeCategory typeCategory, string name);
        /// <summary>
        /// Elimina las categorías de salones que no están vinculadas a ningún salón.
        /// </summary>
        Task DeleteUnusedAreaCategoriesAsync();
    }

    public class CategoryService : ICategoryService
    {
        private readonly SGEDbContext _context;

        public CategoryService(SGEDbContext context)
        {
            _context = context;
        }
        public async Task<List<string>> GetListCategories(TypeCategory typeCategory)
        {

            if (typeCategory == TypeCategory.AreaCategory)
                return await _context.Categories.AsNoTracking()
                    .OfType<AreaCategory>()
                    .Where(c => c.Name != null)
                    .Select(c => c.Name)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToListAsync();

            if (typeCategory == TypeCategory.ItemCategory)
                return await _context.Categories.AsNoTracking()
                    .OfType<ItemCategory>()
                    .Where(c => c.Name != null)
                    .Select(c => c.Name)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToListAsync();

            return new();
        }
        public async Task<int?> SaveCategory(TypeCategory typeCategory, string name)
        {
            // Eliminar espacios al inicio y al final
            name = name.Trim();
        
            // Validar que el nombre no sea vacío o solo contenga espacios
            if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
                return null;
        
            // Validar que solo contenga letras (incluyendo tildes y ñ), números y espacios
            if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"^[\p{L}\p{N}\s]+$"))
                return null;
        
            // Buscar si ya existe una categoría del mismo tipo con el mismo nombre (ignorar espacios y
            // mayúsculas/minúsculas). Solo se trae el Id.
            string normalized = name.Replace(" ", "").ToLower();
            int? exists = await _context.Categories
                .Where(c => c.Type == typeCategory && c.Name.Replace(" ", "").ToLower() == normalized)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync();
            if (exists != null)
                return exists;
            
            Category? category = null;
            if (typeCategory == TypeCategory.AreaCategory){
                AreaCategory save = new(){
                    Type = TypeCategory.AreaCategory,
                    Name = name
                };
                category = save;
                _context.Categories.Add(save);
            }
            if (typeCategory == TypeCategory.ItemCategory){
                ItemCategory save = new(){
                    Type = TypeCategory.ItemCategory,
                    Name = name
                };
                category = save;
                _context.Categories.Add(save);
            }
            await _context.SaveChangesAsync();
            return category?.Id;
        }

        public Task DeleteUnusedAreaCategoriesAsync() => DeleteUnusedAreaCategoriesAsync(_context);

        public static Task DeleteUnusedAreaCategoriesAsync(SGEDbContext context) =>
            context.Categories
                .OfType<AreaCategory>()
                .Where(c => !c.Areas!.Any())
                .ExecuteDeleteAsync();
    }
}
