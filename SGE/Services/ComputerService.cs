using Mapster;
using MapsterMapper;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data;
using Microsoft.EntityFrameworkCore;
using SGE.Data.DTOs;
using SGE.Data.Enums;

namespace SGE.Services
{
    public interface IComputerService
    {
        /// <summary>Datos para ver una computadora. Null si no existe.</summary>
        Task<ComputerDetailsDto?> GetComputerDetails(int ID);
        /// <summary>Datos para editar una computadora. Null si no existe.</summary>
        Task<ComputerFormDto?> GetComputerForm(int ID);
        Task<bool> SaveComputer(ComputerFormDto computer);
        Task EditComputer(ComputerFormDto computer);
        Task DelComputer(int ID);
        Task<List<ComputerDto>> GetListComputerDevices(TypeComputer? computerType = null);
    }

    public class ComputerService : IComputerService
    {
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;

        public ComputerService(SGEDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<bool> SaveComputer(ComputerFormDto save)
        {
            // El mapeo (Data/Mapping/ComputerMapping) crea la clase según el tipo
            Computer computer = save.Type switch
            {
                TypeComputer.Computer => _mapper.Map<Desktop>(save),
                TypeComputer.Netbook => _mapper.Map<Netbook>(save),
                _ => throw new InvalidOperationException("Tipo de computadora desconocido.")
            };
            try
            {
                _context.Computers.Add(computer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task DelComputer(int ID)
        {
            Computer? computer = await _context.Computers.FindAsync(ID);
            if (computer == null)
                throw new InvalidOperationException("No se encontró la Computadora.");
            // El historial de préstamos se conserva: una netbook que ya se prestó no se borra
            if (await _context.LoanAssets.AnyAsync(a => a.NetbookId == ID))
                throw new InvalidOperationException("La netbook tiene préstamos registrados y no se puede eliminar. Cambiale el estado si ya no se usa.");

            _context.Computers.Remove(computer);
            await _context.SaveChangesAsync();
        }

        public async Task<ComputerDetailsDto?> GetComputerDetails(int ID)
        {
            // El mapeo (Data/Mapping/ComputerMapping) se traduce a la consulta: del salón solo trae el nombre
            return await _context.Computers.AsNoTracking()
                .Where(c => c.Id == ID)
                .ProjectToType<ComputerDetailsDto>(_mapper.Config)
                .SingleOrDefaultAsync();
        }

        public async Task<ComputerFormDto?> GetComputerForm(int ID)
        {
            return await _context.Computers.AsNoTracking()
                .Where(c => c.Id == ID)
                .ProjectToType<ComputerFormDto>(_mapper.Config)
                .SingleOrDefaultAsync();
        }

        public async Task EditComputer(ComputerFormDto newpc)
        {
            Computer? computer = await _context.Computers.FindAsync(newpc.Id);
            if (computer == null)
                throw new InvalidOperationException("No se encontró la Computadora.");
            try
            {
                // Copia los datos del formulario sobre la entidad (el Id no se toca)
                switch (computer)
                {
                    case Desktop desktop:
                        var previousLocation = desktop.LocationId;
                        _mapper.Map(newpc, desktop);
                        // En otro salón, la posición del plano vieja no sirve: vuelve a la automática
                        if (desktop.LocationId != previousLocation)
                        {
                            desktop.PlanX = null;
                            desktop.PlanY = null;
                        }
                        break;
                    case Netbook netbook:
                        _mapper.Map(newpc, netbook);
                        break;
                }
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                throw new InvalidOperationException("Error inesperado al editar el Ordenador.");
            }
        }

        public async Task<List<ComputerDto>> GetListComputerDevices(TypeComputer? computerType = null)
        {
            // Sin tipo: todas. Con tipo: solo las de escritorio (Computer) o solo las netbooks.
            IQueryable<Computer> computers = _context.Computers.AsNoTracking();
            if (computerType is { } type)
                computers = computers.Where(c => c.Type == type);

            // El mapeo está en Data/Mapping/ComputerMapping
            return await computers
                .ProjectToType<ComputerDto>(_mapper.Config)
                .ToListAsync();
        }
    }
}
