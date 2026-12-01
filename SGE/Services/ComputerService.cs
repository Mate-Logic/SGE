using Mapster;
using MapsterMapper;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data;
using Microsoft.EntityFrameworkCore;
using SGE.Data.ViewModels;
using SGE.Data.Enums;
using System.Runtime.Intrinsics.Arm;

namespace SGE.Services
{
    public interface IComputerService
    {
        Task<Computer?> GetComputer(int ID);
        Task<bool> SaveComputer(Computer computer);
        Task<Computer?> EditComputer(Computer NewPC);
        Task DelComputer(int ID);
        Task<List<ComputerViewModel>> GetListComputerDevices(TypeComputer? computerType = null);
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

        public async Task<bool> SaveComputer(Computer save)
        {
            try
            {
                if (save is Desktop desktop && desktop.LocationId != 0)
                {
                    desktop.Location = await _context.Areas.FindAsync(desktop.LocationId);
                }
                _context.Computers.Add(save);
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

            _context.Computers.Remove(computer);
            await _context.SaveChangesAsync();
        }

        public async Task<Computer?> GetComputer(int ID)
        {
            Computer? computer = await _context.Computers.FindAsync(ID);

            if (computer is Desktop)
            {
                return _context.Computers
                    .OfType<Desktop>()
                    .Include(c => c.Location)
                    .Where(c => c == computer)
                    .SingleOrDefault();
            }

            return computer;
        }

        public async Task<Computer?> EditComputer(Computer newpc)
        {
            Computer? computer = await _context.Computers.FindAsync(newpc.Id);
            if (computer == null)
                throw new InvalidOperationException("No se encontró la Computadora.");
            try
            {
                computer.Status = newpc.Status;
                computer.DeviceName = newpc.DeviceName;
                computer.OperatingSystem = newpc.OperatingSystem;
                computer.Processor = newpc.Processor;
                computer.RAM = newpc.RAM;
                computer.Storage = newpc.Storage;
                computer.typeStorage = newpc.typeStorage;
                if (computer is Desktop desktop && newpc is Desktop newdesktop)
                { 
                    desktop.LocationId = newdesktop.LocationId;
                    desktop.Location = await _context.Areas.FindAsync(newdesktop.LocationId);
                }
                if (computer is Netbook netbook && newpc is Netbook newnetbook)
                {
                    netbook.Model = newnetbook.Model;
                    netbook.IsAvailable = newnetbook.IsAvailable;
                }
                await _context.SaveChangesAsync();
                return computer;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                throw new InvalidOperationException("Error inesperado al editar el Ordenador.");
            }
        }

        public async Task<List<ComputerViewModel>> GetListComputerDevices(TypeComputer? computerType = null)
        {
            // Sin tipo: todas. Con tipo: solo las de escritorio (Computer) o solo las netbooks.
            IQueryable<Computer> computers = _context.Computers.AsNoTracking();
            if (computerType is { } type)
                computers = computers.Where(c => c.Type == type);

            // El mapeo está en Data/Mapping/ComputerMapping
            return await computers
                .ProjectToType<ComputerViewModel>(_mapper.Config)
                .ToListAsync();
        }
    }
}
