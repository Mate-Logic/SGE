using Mapster;
using MapsterMapper;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using Microsoft.AspNetCore.Components.Authorization;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.Personal;
using Microsoft.EntityFrameworkCore;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using System.Security.Claims;
using SGE.Data;

using SGE.Shared;

namespace SGE.Services
{
    public interface ILoanService
    {
        Task<List<LoanDto>> GetLoanList(TypeLoan typeLoan);
        /// <summary>
        /// Ids de las netbooks u objetos ya prestados ese día (préstamos sin devolver, de cualquier profesor),
        /// para ofrecer solo los disponibles.
        /// </summary>
        Task<List<int>> GetBorrowedAssetIds(TypeLoan typeLoan, DateOnly date);
        /// <summary>Pide un préstamo de netbooks a nombre del usuario conectado.</summary>
        Task RequestNetbookLoan(LoanRequestDto request);
        /// <summary>Pide un préstamo de objetos a nombre del usuario conectado.</summary>
        Task RequestItemLoan(LoanRequestDto request);
        Task<LoanDetailsDto> GetLoanDetails(int Id);
        Task<LoanStatus?> UpdateStatus(int Id, LoanStatus status);
        Task CancelLoan(int Id);
    }

    public class LoanService : ILoanService
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;

        public LoanService(SGEDbContext context, AuthenticationStateProvider authenticationStateProvider, IMapper mapper)
        {
            _context = context;
            _authenticationStateProvider = authenticationStateProvider;
            _mapper = mapper;
        }
        public async Task RequestNetbookLoan(LoanRequestDto request)
        {
            // Fecha, horas y curso coinciden por nombre (Data/Mapping/LoanMapping)
            NetbookLoan loan = _mapper.Map<NetbookLoan>(request);
            await SetNewLoanData(loan);

            loan.Netbooks = await _context.Computers
                .OfType<Netbook>()
                .Where(n => request.AssetIds.Contains(n.Id))
                .ToListAsync();
            if (loan.RequiredDate == DateOnly.FromDateTime(DateTime.Now))
                loan.Netbooks.ForEach(n => n.IsAvailable = false);

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
        }
        public async Task RequestItemLoan(LoanRequestDto request)
        {
            ItemLoan loan = _mapper.Map<ItemLoan>(request);
            await SetNewLoanData(loan);

            loan.Items = await _context.Items
                .OfType<ReturnableItem>()
                .Where(i => request.AssetIds.Contains(i.Id))
                .ToListAsync();

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
        }
        /// <summary>
        /// Datos de un préstamo nuevo que no vienen del formulario: lo pide el usuario conectado,
        /// ahora, y queda pendiente.
        /// </summary>
        private async Task SetNewLoanData(Loan loan)
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            loan.ProfessorId = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            loan.Status = LoanStatus.Pending;
            loan.SubmitDate = DateTime.Now;
        }
        public async Task<LoanDetailsDto> GetLoanDetails(int id)
        {
            TypeLoan? type = await _context.Loans.AsNoTracking()
                .Where(l => l.Id == id)
                .Select(l => (TypeLoan?)l.Type)
                .SingleOrDefaultAsync();

            // El mapeo (Data/Mapping/LoanMapping) se traduce a la consulta: del profesor solo trae el nombre
            LoanDetailsDto? loan = type switch
            {
                TypeLoan.NetbookLoan => await _context.Loans.AsNoTracking().OfType<NetbookLoan>()
                    .Where(l => l.Id == id)
                    .ProjectToType<LoanDetailsDto>(_mapper.Config)
                    .SingleOrDefaultAsync(),
                TypeLoan.ItemLoan => await _context.Loans.AsNoTracking().OfType<ItemLoan>()
                    .Where(l => l.Id == id)
                    .ProjectToType<LoanDetailsDto>(_mapper.Config)
                    .SingleOrDefaultAsync(),
                _ => null
            };
            if (loan == null)
                throw new InvalidOperationException("No se encontró el Préstamo.");

            // Sin repetidos (se hace en memoria: EF no traduce Distinct dentro de una colección proyectada)
            loan.Assets = loan.Assets.Distinct().ToList();
            return loan;
        }
        public async Task<List<LoanDto>> GetLoanList(TypeLoan typeLoan)
        {
            // Autenticación 
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            var personIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Un profesor solo ve sus préstamos
            var onlyOwn = user.IsInRole(AppRoles.Profesor);

            // El mapeo (Data/Mapping/LoanMapping) se traduce a la consulta, con los objetos de cada préstamo
            List<LoanDto> loans = typeLoan switch
            {
                TypeLoan.NetbookLoan => await _context.Loans.AsNoTracking().OfType<NetbookLoan>()
                    .Where(l => !onlyOwn || l.ProfessorId == personIdClaim)
                    .ProjectToType<LoanDto>(_mapper.Config)
                    .ToListAsync(),
                TypeLoan.ItemLoan => await _context.Loans.AsNoTracking().OfType<ItemLoan>()
                    .Where(l => !onlyOwn || l.ProfessorId == personIdClaim)
                    .ProjectToType<LoanDto>(_mapper.Config)
                    .ToListAsync(),
                _ => new()
            };

            // Sin repetidos (se hace en memoria: EF no traduce Distinct dentro de una colección proyectada)
            foreach (var loan in loans)
            {
                loan.Assets = loan.Assets.Distinct().ToList();
                loan.ItemOrientationIds = loan.ItemOrientationIds.Distinct().ToList();
            }
            return loans;
        }
        public async Task<List<int>> GetBorrowedAssetIds(TypeLoan typeLoan, DateOnly date)
        {
            // Solo los ids, filtrados por fecha y estado en la consulta (antes se traían todos los préstamos)
            return typeLoan switch
            {
                TypeLoan.NetbookLoan => await _context.Loans.AsNoTracking().OfType<NetbookLoan>()
                    .Where(l => l.RequiredDate == date && l.Status != LoanStatus.Returned)
                    .SelectMany(l => l.Netbooks.Select(n => n.Id))
                    .Distinct()
                    .ToListAsync(),
                TypeLoan.ItemLoan => await _context.Loans.AsNoTracking().OfType<ItemLoan>()
                    .Where(l => l.RequiredDate == date && l.Status != LoanStatus.Returned)
                    .SelectMany(l => l.Items.Select(i => i.Id))
                    .Distinct()
                    .ToListAsync(),
                _ => new()
            };
        }
        public async Task<LoanStatus?> UpdateStatus(int Id, LoanStatus status )
        {
            Loan? loan = await _context.Loans.FirstOrDefaultAsync(l => l.Id == Id);

            if (loan == null || loan.Status == status) return null;

            loan.Status = status;

            if (status == LoanStatus.Returned && loan.RequiredDate == DateOnly.FromDateTime(DateTime.Now)
                && loan is NetbookLoan netbookLoan)
                await ReleaseNetbooks(netbookLoan);

            await _context.SaveChangesAsync();
            return loan.Status;
        }
        public async Task CancelLoan(int Id)
        {
            Loan? loan = await _context.Loans.FirstOrDefaultAsync(l => l.Id == Id);

            if (loan == null) return;

            if (loan is NetbookLoan netbookLoan && loan.RequiredDate == DateOnly.FromDateTime(DateTime.Now))
                await ReleaseNetbooks(netbookLoan);

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();
        }
        /// <summary>
        /// Vuelve a dejar disponibles las netbooks del préstamo. Las carga solo cuando hace falta
        /// (antes no se cargaban, así que nunca se liberaban).
        /// </summary>
        private async Task ReleaseNetbooks(NetbookLoan loan)
        {
            await _context.Entry(loan).Collection(l => l.Netbooks).LoadAsync();
            loan.Netbooks.ForEach(n => n.IsAvailable = true);
        }
    }
}
