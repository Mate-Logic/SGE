using System.Linq.Expressions;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;

namespace SGE.Services
{
    /// <summary>
    /// Préstamos del lado del profesor (reservar, ver los suyos, cancelar) y consultas comunes
    /// (detalle con el historial). La entrega, los cambios y las devoluciones están en LoanDeskService.
    /// </summary>
    public interface ILoanService
    {
        /// <summary>Préstamos recientes y futuros: el profesor ve los suyos; EMATP y directivos, todos.</summary>
        Task<List<LoanDto>> GetLoansAsync();
        /// <summary>Netbooks libres en un horario (las que funcionan, menos las reservadas en horarios que se superponen).</summary>
        Task<NetbookAvailabilityDto> GetNetbookAvailabilityAsync(DateOnly date, TimeOnly start, TimeOnly finish);
        /// <summary>Reserva una cantidad de netbooks a nombre del profesor conectado.</summary>
        Task<OperationResult> ReserveNetbooksAsync(LoanReservationDto reservation);
        /// <summary>Objetos que se pueden prestar, con su disponibilidad en el horario.</summary>
        Task<List<LoanableItemDto>> GetLoanableItemsAsync(DateOnly date, TimeOnly start, TimeOnly finish);
        /// <summary>Reserva objetos concretos a nombre del profesor conectado.</summary>
        Task<OperationResult> ReserveItemsAsync(LoanReservationDto reservation);
        /// <summary>Cancela una reserva (la cancela quien la hizo o el EMATP que la gestiona).</summary>
        Task<OperationResult> CancelAsync(int loanId);
        /// <summary>Detalle del préstamo con sus netbooks u objetos y todo su historial.</summary>
        Task<LoanDetailsDto> GetLoanDetailsAsync(int loanId);
    }

    public class LoanService(SGEDbContext context, IMapper mapper, AuthenticationStateProvider authenticationStateProvider) : ILoanService
    {
        /// <summary>Cuántos días hacia atrás muestra la lista de préstamos</summary>
        private const int HistoryDays = 60;

        public async Task<List<LoanDto>> GetLoansAsync()
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            var from = Today.AddDays(-HistoryDays);

            var loans = await context.Loans.AsNoTracking()
                .Where(l => l.RequiredDate >= from)
                .Where(l => user.CanSeeAllLoans || l.ProfessorId == user.Id)
                .OrderByDescending(l => l.RequiredDate).ThenByDescending(l => l.StartTime)
                .ProjectToType<LoanDto>(mapper.Config)
                .ToListAsync();
            loans.ForEach(SetTimeFlags);
            return loans;
        }

        public async Task<NetbookAvailabilityDto> GetNetbookAvailabilityAsync(DateOnly date, TimeOnly start, TimeOnly finish)
        {
            // Netbooks que funcionan (las que tienen fallas o están en mantenimiento no se prestan)
            var total = await context.Computers.OfType<Netbook>()
                .CountAsync(n => n.Status == ComputerStatus.Operativo);

            // Reservas de ese día cuyo horario se superpone
            var reserved = await context.Loans.OfType<NetbookLoan>()
                .Where(l => l.Status == LoanStatus.Pending && l.RequiredDate == date
                    && l.StartTime < finish && start < l.FinishTime)
                .SumAsync(l => l.Quantity ?? 0);

            // Las que están afuera y no vuelven antes de que empiece el horario (incluidas las atrasadas)
            var stillOut = await context.LoanAssets
                .Where(StillOutAt(date, start))
                .CountAsync(a => a.NetbookId != null && a.Netbook!.Status == ComputerStatus.Operativo);

            return new NetbookAvailabilityDto { Total = total, Available = Math.Max(0, total - reserved - stillOut) };
        }

        public async Task<OperationResult> ReserveNetbooksAsync(LoanReservationDto reservation)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            if (!user.IsProfessor || user.Id is null)
                return OperationResult.Fail("Solo los profesores pueden reservar.");
            if (ValidateSchedule(reservation) is { } invalid)
                return invalid;
            if (reservation.Quantity < 1)
                return OperationResult.Fail("Indicá cuántas netbooks necesitás.");

            // En fila con las demás operaciones de netbooks: dos reservas a la vez no pueden tomar las mismas
            await using var transaction = await LoanLocks.BeginAsync(context);
            await LoanLocks.LockNetbooksAsync(context);

            var availability = await GetNetbookAvailabilityAsync(reservation.RequiredDate, reservation.StartTime, reservation.FinishTime);
            if (reservation.Quantity > availability.Available)
                return OperationResult.Fail(availability.Available == 0
                    ? "No quedan netbooks libres en ese horario."
                    : $"En ese horario quedan {availability.Available} netbooks libres.");

            var loan = mapper.Map<NetbookLoan>(reservation);
            NewReservation(loan, user);
            loan.Quantity = reservation.Quantity;
            loan.Events.Add(Event(LoanEventType.Reserved, user,
                $"{reservation.Quantity} netbooks · {reservation.StartTime:HH\\:mm} a {reservation.FinishTime:HH\\:mm} · {reservation.SchoolGrade}"));

            context.Loans.Add(loan);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return OperationResult.Ok();
        }

        public async Task<List<LoanableItemDto>> GetLoanableItemsAsync(DateOnly date, TimeOnly start, TimeOnly finish)
        {
            var busyIds = await BusyItemIds(date, start, finish).ToListAsync();

            // Solo los objetos que se devuelven (los consumibles no se prestan)
            // El mapeo (Data/Mapping/ItemMapping) se traduce a la consulta
            var items = await context.Items.OfType<ReturnableItem>().AsNoTracking()
                .OrderBy(i => i.Name)
                .ProjectToType<LoanableItemDto>(mapper.Config)
                .ToListAsync();
            var busy = busyIds.ToHashSet();
            items.ForEach(i => i.Available = !busy.Contains(i.Id));
            return items;
        }

        public async Task<OperationResult> ReserveItemsAsync(LoanReservationDto reservation)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            if (!user.IsProfessor || user.Id is null)
                return OperationResult.Fail("Solo los profesores pueden reservar.");
            if (ValidateSchedule(reservation) is { } invalid)
                return invalid;
            var ids = reservation.ItemIds.Distinct().ToList();
            if (ids.Count == 0)
                return OperationResult.Fail("Elegí los objetos que necesitás.");

            // En fila con las demás operaciones sobre estos objetos: dos reservas a la vez no pueden tomar el mismo
            await using var transaction = await LoanLocks.BeginAsync(context);
            await LoanLocks.LockItemsAsync(context, ids);

            var items = await context.Items.OfType<ReturnableItem>()
                .Where(i => ids.Contains(i.Id))
                .Select(i => new { i.Id, i.Name, i.Code })
                .ToListAsync();
            if (items.Count != ids.Count)
                return OperationResult.Fail("Alguno de los objetos ya no existe o no se presta.");

            var busy = await BusyItemIds(reservation.RequiredDate, reservation.StartTime, reservation.FinishTime)
                .Where(id => ids.Contains(id)).ToListAsync();
            if (busy.Count > 0)
                return OperationResult.Fail("Alguno de los objetos ya está reservado o prestado en ese horario: "
                    + string.Join(", ", items.Where(i => busy.Contains(i.Id)).Select(i => i.Name)));

            var loan = mapper.Map<ItemLoan>(reservation);
            NewReservation(loan, user);
            loan.Assets = ids.Select(id => new LoanAsset { ItemId = id }).ToList();
            loan.Events.Add(Event(LoanEventType.Reserved, user,
                $"{string.Join(", ", items.Select(i => $"{i.Name} ({i.Code})"))} · {reservation.StartTime:HH\\:mm} a {reservation.FinishTime:HH\\:mm} · {reservation.SchoolGrade}"));

            context.Loans.Add(loan);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> CancelAsync(int loanId)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);

            // En fila con la entrega: que no se cancele una reserva mientras se está entregando
            await using var transaction = await LoanLocks.BeginAsync(context);
            await LoanLocks.LockLoansAsync(context, [loanId]);

            var loan = await context.Loans.FirstOrDefaultAsync(l => l.Id == loanId);
            if (loan is null)
                return OperationResult.Fail("El préstamo ya no existe.");
            if (loan.Status != LoanStatus.Pending)
                return OperationResult.Fail("Solo se pueden cancelar las reservas que todavía no se entregaron.");

            var isOwner = loan.ProfessorId == user.Id;
            var manages = loan is NetbookLoan ? user.ManagesNetbooks
                : user.CanManageItems(await context.LoanAssets.Where(a => a.LoanId == loanId && a.Item != null)
                    .Select(a => a.Item!.OrientationId).ToListAsync());
            if (!isOwner && !manages)
                return OperationResult.Fail("No podés cancelar este préstamo.");

            loan.Status = LoanStatus.Cancelled;
            context.LoanEvents.Add(Event(LoanEventType.Cancelled, user, null, loanId));
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return OperationResult.Ok();
        }

        public async Task<LoanDetailsDto> GetLoanDetailsAsync(int loanId)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);

            // El mapeo (Data/Mapping/LoanMapping) se traduce a la consulta, con netbooks u objetos e historial
            var details = await context.Loans.AsNoTracking()
                .Where(l => l.Id == loanId && (user.CanSeeAllLoans || l.ProfessorId == user.Id))
                .ProjectToType<LoanDetailsDto>(mapper.Config)
                .SingleOrDefaultAsync()
                ?? throw new InvalidOperationException("No se encontró el préstamo.");

            // En orden: netbooks u objetos como se agregaron; historial por fecha
            details.Assets = details.Assets.OrderBy(a => a.Id).ToList();
            details.Events = details.Events.OrderBy(e => e.At).ToList();
            details.IsOverdue = details.Status == LoanStatus.Busy && IsPast(details.RequiredDate, details.FinishTime)
                && details.Assets.Any(a => a.DeliveredAt != null && a.ReturnedAt == null);
            return details;
        }

        // ---------- Auxiliares ----------

        private static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

        /// <summary>Si ya pasó ese día y hora</summary>
        internal static bool IsPast(DateOnly date, TimeOnly time) =>
            date < Today || (date == Today && time < TimeOnly.FromDateTime(DateTime.Now));

        /// <summary>Atrasado (entregado y vencido) o sin retirar (reservado y vencido)</summary>
        internal static void SetTimeFlags(LoanDto loan)
        {
            var past = IsPast(loan.RequiredDate, loan.FinishTime);
            loan.IsOverdue = past && loan.Status == LoanStatus.Busy && loan.DeliveredCount > loan.ReturnedCount;
            loan.IsExpired = past && loan.Status == LoanStatus.Pending;
        }

        private static OperationResult? ValidateSchedule(LoanReservationDto reservation)
        {
            if (reservation.FinishTime <= reservation.StartTime)
                return OperationResult.Fail("La hora de devolución tiene que ser posterior a la de inicio.");
            if (IsPast(reservation.RequiredDate, reservation.FinishTime))
                return OperationResult.Fail("El horario elegido ya pasó.");
            if (string.IsNullOrWhiteSpace(reservation.SchoolGrade))
                return OperationResult.Fail("Indicá el curso.");
            return null;
        }

        /// <summary>
        /// Netbooks u objetos que todavía van a estar afuera cuando empiece el horario (día y hora de
        /// inicio): los que se tienen que devolver después de esa hora y los atrasados (ya vencieron y no
        /// volvieron, así que no se sabe cuándo vuelven). Los que se devuelven antes de que empiece no lo
        /// ocupan: si se prestaron de 10 a 12, quedan libres para una reserva de 14 a 15.
        /// </summary>
        internal static Expression<Func<LoanAsset, bool>> StillOutAt(DateOnly date, TimeOnly start)
        {
            var today = Today;
            var now = TimeOnly.FromDateTime(DateTime.Now);
            return a => a.DeliveredAt != null && a.ReturnedAt == null
                && (a.Loan.RequiredDate > date
                    || (a.Loan.RequiredDate == date && a.Loan.FinishTime > start)
                    || a.Loan.RequiredDate < today
                    || (a.Loan.RequiredDate == today && a.Loan.FinishTime < now));
        }

        /// <summary>
        /// Objetos ocupados en ese horario: reservados en reservas que se superponen, y los que están
        /// afuera y no vuelven antes de que empiece (ver <see cref="StillOutAt"/>).
        /// </summary>
        private IQueryable<int> BusyItemIds(DateOnly date, TimeOnly start, TimeOnly finish)
        {
            var reserved = context.LoanAssets
                .Where(a => a.ItemId != null && a.DeliveredAt == null && a.Loan.Status == LoanStatus.Pending
                    && a.Loan.RequiredDate == date && a.Loan.StartTime < finish && start < a.Loan.FinishTime)
                .Select(a => a.ItemId!.Value);
            var stillOut = context.LoanAssets
                .Where(StillOutAt(date, start))
                .Where(a => a.ItemId != null)
                .Select(a => a.ItemId!.Value);
            return reserved.Union(stillOut);
        }

        private static void NewReservation(Loan loan, LoanUser user)
        {
            loan.ProfessorId = user.Id!;
            loan.Status = LoanStatus.Pending;
            loan.SubmitDate = DateTime.Now;
            loan.SchoolGrade = loan.SchoolGrade?.Trim();
        }

        internal static LoanEvent Event(LoanEventType type, LoanUser user, string? detail, int loanId = 0, int? requestId = null) => new()
        {
            LoanId = loanId,
            Type = type,
            At = DateTime.Now,
            PerformedById = user.Id,
            PerformedByName = user.Name,
            Detail = detail,
            RequestId = requestId
        };
    }
}
