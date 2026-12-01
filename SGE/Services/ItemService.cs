using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.Enums;
using SGE.Data.Models.Categories;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.ViewModels;
using System.Text;

namespace SGE.Services
{
    public interface IItemService
    {
        /// <summary>
        /// Ítems del depósito de una orientación (los suyos y los de uso general, sin orientación).
        /// Con null devuelve los de todos los depósitos.
        /// </summary>
        Task<List<ItemViewModel?>> GetListItems(int? depotOrientationId = null);
        Task<Item?> SaveItem(Item Item);
        Task<ItemViewModel?> GetItemViewModel(int Id);
        Task DeleteItem(int ID);
        Task<string> GenerateUniqueCodeAsync();
    }

    public class ItemService : IItemService
    {
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;

        public ItemService(SGEDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task DeleteItem(int ID)
        {
            var Item = await _context.Items.FindAsync(ID);
            if (Item == null)
                throw new InvalidOperationException("No se encontró el Objeto.");

            _context.Items.Remove(Item);
            await _context.SaveChangesAsync();
        }

        public async Task<ItemViewModel?> GetItemViewModel(int ID)
        {
            // El mapeo (Data/Mapping/ItemMapping) se traduce a la consulta: trae categoría, imagen y orientación
            ItemViewModel? item = await _context.Items.AsNoTracking()
                .Where(i => i.Id == ID)
                .ProjectToType<ItemViewModel>(_mapper.Config)
                .SingleOrDefaultAsync();

            return item ?? throw new InvalidOperationException("No se encontró el Objeto.");
        }

        public async Task<List<ItemViewModel?>> GetListItems(int? depotOrientationId = null)
        {
            // Los ítems sin orientación son de uso general y aparecen en el depósito de todas las orientaciones
            // El mapeo (Data/Mapping/ItemMapping) se traduce a la consulta: categoría, imagen y orientación
            // vienen en la misma consulta (antes se hacía una consulta extra por cada ítem para la categoría)
            List<ItemViewModel> items = await _context.Items.AsNoTracking()
                .Where(item => depotOrientationId == null || item.OrientationId == null || item.OrientationId == depotOrientationId)
                .ProjectToType<ItemViewModel>(_mapper.Config)
                .ToListAsync();

            return items.ToList<ItemViewModel?>();
        }

        public async Task<Item?> SaveItem(Item save)
        {
            try
            {
                _context.Items.Add(save);
                await _context.SaveChangesAsync();

                return _context.Items.Where(a => a == save).SingleOrDefault();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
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
            var random = new Random();
            var code = new StringBuilder(4);

            for (int i = 0; i < 4; i++)
            {
                code.Append(chars[random.Next(chars.Length)]);
            }

            return code.ToString();
        }
    }
}
