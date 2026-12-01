using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.Enums;
using SGE.Data.Models.Categories;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.DTOs;
using System.Text;

namespace SGE.Services
{
    public interface IItemService
    {
        /// <summary>
        /// Ítems del depósito de una orientación (los suyos y los de uso general, sin orientación).
        /// Con null devuelve los de todos los depósitos.
        /// </summary>
        Task<List<ItemDto>> GetListItems(int? depotOrientationId = null);
        /// <summary>Guarda un objeto nuevo. Devuelve su Id, o null si no se pudo guardar.</summary>
        Task<int?> SaveItem(ItemFormDto item);
        Task<ItemDto> GetItem(int Id);
        Task DeleteItem(int ID);
        Task<string> GenerateUniqueCodeAsync();
    }

    public class ItemService : IItemService
    {
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;
        private readonly ICategoryService _categoryService;

        public ItemService(SGEDbContext context, IMapper mapper, ICategoryService categoryService)
        {
            _context = context;
            _mapper = mapper;
            _categoryService = categoryService;
        }

        public async Task DeleteItem(int ID)
        {
            var Item = await _context.Items.FindAsync(ID);
            if (Item == null)
                throw new InvalidOperationException("No se encontró el Objeto.");
            // El historial de préstamos se conserva: un objeto que ya se prestó no se borra
            if (await _context.LoanAssets.AnyAsync(a => a.ItemId == ID))
                throw new InvalidOperationException("El objeto tiene préstamos registrados y no se puede eliminar.");

            _context.Items.Remove(Item);
            await _context.SaveChangesAsync();
        }

        public async Task<ItemDto> GetItem(int ID)
        {
            // El mapeo (Data/Mapping/ItemMapping) se traduce a la consulta: trae categoría, imagen y orientación
            ItemDto? item = await _context.Items.AsNoTracking()
                .Where(i => i.Id == ID)
                .ProjectToType<ItemDto>(_mapper.Config)
                .SingleOrDefaultAsync();

            return item ?? throw new InvalidOperationException("No se encontró el Objeto.");
        }

        public async Task<List<ItemDto>> GetListItems(int? depotOrientationId = null)
        {
            // Los ítems sin orientación son de uso general y aparecen en el depósito de todas las orientaciones
            // El mapeo (Data/Mapping/ItemMapping) se traduce a la consulta: categoría, imagen y orientación
            // vienen en la misma consulta (antes se hacía una consulta extra por cada ítem para la categoría)
            return await _context.Items.AsNoTracking()
                .Where(item => depotOrientationId == null || item.OrientationId == null || item.OrientationId == depotOrientationId)
                .ProjectToType<ItemDto>(_mapper.Config)
                .ToListAsync();
        }

        public async Task<int?> SaveItem(ItemFormDto save)
        {
            // El mapeo (Data/Mapping/ItemMapping) crea la clase según el tipo
            Item? item = save.Type switch
            {
                TypeItem.ReturnableItem => _mapper.Map<ReturnableItem>(save),
                TypeItem.ConsumableItem => _mapper.Map<ConsumableItem>(save),
                _ => null
            };
            if (item == null)
                return null;

            try
            {
                item.Category = await GetOrCreateCategory(save.Category);

                _context.Items.Add(item);
                await _context.SaveChangesAsync();
                return item.Id;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Categoría de objetos con ese nombre; si no existe, la crea. Null si no hay nombre o no es válido.
        /// </summary>
        private async Task<ItemCategory?> GetOrCreateCategory(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            int? categoryId = await _categoryService.SaveCategory(TypeCategory.ItemCategory, name);
            if (categoryId is null)
                return null;

            // Si el nombre ya existe como categoría de salones, no se usa
            return await _context.Categories
                .OfType<ItemCategory>()
                .FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task<string> GenerateUniqueCodeAsync()
        {
            string code;
            bool isUnique;

            do
            {
                code = GenerateRandomCode();
                isUnique = !await _context.Items.AnyAsync(e => e.Code == code);
            }
            while (!isUnique);

            return code;
        }

        private string GenerateRandomCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var code = new StringBuilder(4);

            for (int i = 0; i < 4; i++)
            {
                code.Append(chars[Random.Shared.Next(chars.Length)]);
            }

            return code.ToString();
        }
    }
}
