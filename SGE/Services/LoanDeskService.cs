using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.Personal;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using SGE.Shared;

namespace SGE.Services
{
    /// <summary>
    /// Préstamos del lado del EMATP: entregar reservas, prestar sin reserva, cambiar netbooks u objetos
    /// durante el préstamo y registrar las devoluciones. Las netbooks las gestiona el EMATP responsable
    /// de computadoras; los objetos, el EMATP de su depósito. Todo queda en el historial del préstamo.
    /// </summary>
    public interface ILoanDeskService
    {
        /// <summary>Reservas sin entregar, por día y hora (incluye las vencidas sin retirar).</summary>
        Task<List<LoanDto>> GetReservationsAsync(TypeLoan type);
        /// <summary>Netbooks u objetos que se pueden entregar ahora (no están afuera).</summary>
        Task<List<AvailableAssetDto>> GetAvailableNowAsync(TypeLoan type);
        /// <summary>Entrega una reserva con las netbooks u objetos elegidos.</summary>
        Task<OperationResult> DeliverAsync(int loanId, List<int> assetIds);
        /// <summary>Préstamo en el momento, sin reserva: se crea y se entrega.</summary>
        Task<OperationResult> DeliverWalkInAsync(TypeLoan type, WalkInLoanDto loan);
        /// <summary>Lo que está afuera, con búsqueda por nombre, profesor o curso.</summary>
        Task<List<OutAssetDto>> GetOutAssetsAsync(TypeLoan type, string? search);
        /// <summary>Registra la devolución de una o varias netbooks u objetos.</summary>
        Task<OperationResult> ReturnAsync(List<ReturnAssetDto> returns);
        /// <summary>Cambia una netbook u objeto prestado por otro, con su motivo.</summary>
        Task<OperationResult> SwapAsync(SwapAssetDto swap);
        /// <summary>Marca una reserva que no se retiró.</summary>
        Task<OperationResult> MarkNotPickedUpAsync(int loanId);
        /// <summary>Netbooks del inventario con su situación (disponible o prestada).</summary>
        Task<List<NetbookStatusDto>> GetNetbooksStatusAsync();
        /// <summary>Por qué préstamos pasó una netbook.</summary>
        Task<List<NetbookHistoryDto>> GetNetbookHistoryAsync(int netbookId);
        /// <summary>Profesores, para el préstamo sin reserva.</summary>
        Task<List<PersonOptionDto>> GetProfessorsAsync();
    }

    public class LoanDeskService(
        SGEDbContext context,
        IMapper mapper,
        AuthenticationStateProvider authenticationStateProvider,
        IRequestService requests) : ILoanDeskService
    {
        public async Task<List<LoanDto>> GetReservationsAsync(TypeLoan type)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            if (!CanManage(user, type))
                return new();

            var loans = await context.Loans.AsNoTracking()
                .Where(l => l.Type == type && l.Status == LoanStatus.Pending)
                .OrderBy(l => l.RequiredDate).ThenBy(l => l.StartTime)
                .ProjectToType<LoanDto>(mapper.Config)
                .ToListAsync();
            loans.ForEach(LoanService.SetTimeFlags);
            return type == TypeLoan.ItemLoan
                ? loans.Where(l => user.CanManageItems(l.ItemOrientationIds)).ToList()
                : loans;
        }

        public async Task<List<AvailableAssetDto>> GetAvailableNowAsync(TypeLoan type)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            if (!CanManage(user, type))
                return new();

            // El mapeo (Data/Mapping/LoanMapping) se traduce a la consulta
            if (type == TypeLoan.NetbookLoan)
                return await context.Computers.OfType<Netbook>().AsNoTracking()
                    .Where(n => n.Status == ComputerStatus.Operativo
                        && !n.LoanAssets.Any(a => a.DeliveredAt != null && a.ReturnedAt == null))
                    .OrderBy(n => n.DeviceName)
                    .ProjectToType<AvailableAssetDto>(mapper.Config)
                    .ToListAsync();

            var depot = user.DepotOrientationId;
            return await context.Items.OfType<ReturnableItem>().AsNoTracking()
                .Where(i => (depot == null || i.OrientationId == null || i.OrientationId == depot)
                    && !i.LoanAssets.Any(a => a.DeliveredAt != null && a.ReturnedAt == null))
                .OrderBy(i => i.Name)
                .ProjectToType<AvailableAssetDto>(mapper.Config)
                .ToListAsync();
        }

        public async Task<OperationResult> DeliverAsync(int loanId, List<int> assetIds)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            var ids = assetIds.Distinct().ToList();

            // En fila: que no se entregue dos veces (o se cancele mientras se entrega) ni se entreguen
            // las mismas netbooks u objetos a dos préstamos a la vez
            await using var transaction = await LoanLocks.BeginAsync(context);
            await LoanLocks.LockLoansAsync(context, [loanId]);
            var type = await context.Loans.Where(l => l.Id == loanId).Select(l => (TypeLoan?)l.Type).FirstOrDefaultAsync();
            if (type == TypeLoan.NetbookLoan)
                await LoanLocks.LockNetbooksAsync(context);
            else if (type == TypeLoan.ItemLoan)
                await LoanLocks.LockItemsAsync(context, ids);

            var loan = await context.Loans.Include(l => l.Assets).FirstOrDefaultAsync(l => l.Id == loanId);
            if (loan is null)
                return OperationResult.Fail("El préstamo ya no existe.");
            if (!await CanManageLoan(user, loan))
                return OperationResult.Fail("No gestionás este préstamo.");
            if (loan.Status != LoanStatus.Pending)
                return OperationResult.Fail("El préstamo ya se entregó o se cerró.");

            if (ids.Count == 0)
                return OperationResult.Fail(loan.Type == TypeLoan.NetbookLoan ? "Elegí las netbooks que entregás." : "Elegí los objetos que entregás.");
            var names = await AvailableNames(loan.Type, ids, user);
            if (names is null)
                return OperationResult.Fail("Alguna de las elegidas ya no está disponible (está prestada, tiene fallas o no existe).");

            var now = DateTime.Now;
            var checkStart = EffectiveStart(loan.RequiredDate, loan.StartTime, loan.FinishTime, now);
            string detail;
            if (loan.Type == TypeLoan.NetbookLoan)
            {
                // Si se entregan más netbooks de las reservadas, las extras no pueden quitarle lugar a otras reservas
                if (loan.Quantity is { } reservedQuantity && ids.Count > reservedQuantity
                    && await CheckNetbookReservationsAsync(loan.RequiredDate, checkStart, loan.FinishTime, ids.Count, loan.Id) is { } conflict)
                    return conflict;

                loan.Assets.AddRange(ids.Select(id => new LoanAsset { NetbookId = id, DeliveredAt = now }));
                detail = JoinNames(ids, names) + (loan.Quantity is { } quantity && quantity != ids.Count ? $" (se reservaron {quantity})" : "");
            }
            else
            {
                // Objetos: se entregan los elegidos; los que no estaban en esta reserva no pueden estar reservados por otro
                var addedIds = ids.Where(id => loan.Assets.All(a => a.ItemId != id)).ToList();
                if (await CheckItemReservationsAsync(loan.RequiredDate, checkStart, loan.FinishTime, addedIds, names, loan.Id) is { } conflict)
                    return conflict;

                var notDelivered = loan.Assets.Where(a => a.DeliveredAt == null && !ids.Contains(a.ItemId!.Value)).ToList();
                foreach (var asset in loan.Assets.Where(a => a.DeliveredAt == null && ids.Contains(a.ItemId!.Value)))
                    asset.DeliveredAt = now;
                foreach (var id in addedIds)
                    loan.Assets.Add(new LoanAsset { ItemId = id, DeliveredAt = now });
                var notDeliveredNames = notDelivered.Count == 0 ? null
                    : await context.Items.Where(i => notDelivered.Select(a => a.ItemId).Contains(i.Id)).Select(i => i.Name).ToListAsync();
                notDelivered.ForEach(a => context.LoanAssets.Remove(a));
                detail = JoinNames(ids, names) + (notDeliveredNames is null ? "" : $" · no se entregaron: {string.Join(", ", notDeliveredNames)}");
            }

            loan.Status = LoanStatus.Busy;
            loan.Events.Add(LoanService.Event(LoanEventType.Delivered, user, detail));
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> DeliverWalkInAsync(TypeLoan type, WalkInLoanDto walkIn)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            if (!CanManage(user, type))
                return OperationResult.Fail("No gestionás estos préstamos.");
            if (string.IsNullOrEmpty(walkIn.ProfessorId) || !await context.People.OfType<Professor>().AnyAsync(p => p.PersonId == walkIn.ProfessorId))
                return OperationResult.Fail("Elegí el profesor.");
            if (string.IsNullOrWhiteSpace(walkIn.SchoolGrade))
                return OperationResult.Fail("Indicá el curso.");
            var now = DateTime.Now;
            var start = new TimeOnly(now.Hour, now.Minute);
            if (walkIn.FinishTime <= start)
                return OperationResult.Fail("La hora de devolución tiene que ser posterior a la hora actual.");

            var ids = walkIn.AssetIds.Distinct().ToList();
            if (ids.Count == 0)
                return OperationResult.Fail(type == TypeLoan.NetbookLoan ? "Elegí las netbooks que entregás." : "Elegí los objetos que entregás.");

            // En fila con las demás entregas y reservas: que no se entregue la misma netbook u objeto dos veces
            await using var transaction = await LoanLocks.BeginAsync(context);
            if (type == TypeLoan.NetbookLoan)
                await LoanLocks.LockNetbooksAsync(context);
            else
                await LoanLocks.LockItemsAsync(context, ids);

            var names = await AvailableNames(type, ids, user);
            if (names is null)
                return OperationResult.Fail("Alguna de las elegidas ya no está disponible (está prestada, tiene fallas o no existe).");

            // Quien ya reservó tiene prioridad: un préstamo sin reserva no puede ocupar netbooks u objetos
            // comprometidos en reservas que se superponen con este horario.
            var today = DateOnly.FromDateTime(now);
            var reservationConflict = type == TypeLoan.NetbookLoan
                ? await CheckNetbookReservationsAsync(today, start, walkIn.FinishTime, ids.Count)
                : await CheckItemReservationsAsync(today, start, walkIn.FinishTime, ids, names);
            if (reservationConflict is not null)
                return reservationConflict;

            Loan loan = type == TypeLoan.NetbookLoan ? new NetbookLoan { Quantity = ids.Count } : new ItemLoan();
            loan.ProfessorId = walkIn.ProfessorId;
            loan.Status = LoanStatus.Busy;
            loan.SubmitDate = now;
            loan.RequiredDate = DateOnly.FromDateTime(now);
            loan.StartTime = start;
            loan.FinishTime = walkIn.FinishTime;
            loan.SchoolGrade = walkIn.SchoolGrade.Trim();
            loan.Assets = ids.Select(id => type == TypeLoan.NetbookLoan
                ? new LoanAsset { NetbookId = id, DeliveredAt = now }
                : new LoanAsset { ItemId = id, DeliveredAt = now }).ToList();
            loan.Events.Add(LoanService.Event(LoanEventType.Delivered, user, $"Sin reserva · {JoinNames(ids, names)}"));

            context.Loans.Add(loan);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return OperationResult.Ok();
        }

        public async Task<List<OutAssetDto>> GetOutAssetsAsync(TypeLoan type, string? search)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            if (!CanManage(user, type))
                return new();

            var query = context.LoanAssets.AsNoTracking()
                .Where(a => a.DeliveredAt != null && a.ReturnedAt == null && a.Loan.Type == type);
            if (type == TypeLoan.ItemLoan && user.DepotOrientationId is { } depot)
                query = query.Where(a => a.Item!.OrientationId == null || a.Item.OrientationId == depot);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();
                query = query.Where(a => (a.Netbook != null && a.Netbook.DeviceName!.Contains(text))
                    || (a.Item != null && (a.Item.Name.Contains(text) || a.Item.Code.Contains(text)))
                    || a.Loan.Professor.Name!.Contains(text) || a.Loan.Professor.Surname!.Contains(text)
                    || a.Loan.SchoolGrade!.Contains(text));
            }

            // El mapeo (Data/Mapping/LoanMapping) se traduce a la consulta
            var assets = await query
                .OrderBy(a => a.Loan.RequiredDate).ThenBy(a => a.Loan.FinishTime)
                .ProjectToType<OutAssetDto>(mapper.Config)
                .ToListAsync();
            assets.ForEach(a => a.IsOverdue = LoanService.IsPast(a.RequiredDate, a.FinishTime));
            return assets;
        }

        public async Task<OperationResult> ReturnAsync(List<ReturnAssetDto> returns)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            var ids = returns.Select(r => r.LoanAssetId).Distinct().ToList();
            if (ids.Count == 0)
                return OperationResult.Fail("Elegí qué se devuelve.");
            if (returns.Any(r => r.HasProblem && string.IsNullOrWhiteSpace(r.ProblemDescription)))
                return OperationResult.Fail("Describí el problema de lo que volvió con fallas.");

            // En fila: que no se registre dos veces la misma devolución. Si vuelve alguna netbook,
            // también con las reservas de netbooks (una que vuelve con fallas deja de contar como libre).
            await using var transaction = await LoanLocks.BeginAsync(context);
            var locked = await context.LoanAssets.Where(a => ids.Contains(a.Id))
                .Select(a => new { a.LoanId, IsNetbook = a.NetbookId != null })
                .ToListAsync();
            await LoanLocks.LockLoansAsync(context, locked.Select(a => a.LoanId));
            if (locked.Any(a => a.IsNetbook))
                await LoanLocks.LockNetbooksAsync(context);

            var assets = await context.LoanAssets
                .Include(a => a.Loan)
                .Include(a => a.Netbook)
                .Include(a => a.Item)
                .Where(a => ids.Contains(a.Id) && a.DeliveredAt != null && a.ReturnedAt == null)
                .ToListAsync();
            if (assets.Count != ids.Count)
                return OperationResult.Fail("Alguna ya se devolvió.");
            foreach (var loan in assets.Select(a => a.Loan).Distinct())
                if (!await CanManageLoan(user, loan))
                    return OperationResult.Fail("No gestionás alguno de esos préstamos.");

            var now = DateTime.Now;
            var problems = returns.Where(r => r.HasProblem).ToDictionary(r => r.LoanAssetId, r => r.ProblemDescription!.Trim());
            foreach (var group in assets.GroupBy(a => a.Loan))
            {
                var loan = group.Key;
                var parts = new List<string>();
                int? requestId = null;
                foreach (var asset in group)
                {
                    asset.ReturnedAt = now;
                    asset.ReturnReason = LoanReturnReason.Normal;
                    if (problems.TryGetValue(asset.Id, out var description))
                    {
                        asset.ReturnReason = LoanReturnReason.Failure;
                        asset.ReturnNote = description;
                        // Netbook con falla: reporte de fallo (queda «con fallas» hasta que se resuelva)
                        if (asset.NetbookId is { } netbookId)
                        {
                            asset.RequestId = await requests.CreateComputerRequestAsync(netbookId, loan.ProfessorId, new ComputerRequestDto
                            {
                                Type = TypeRequest.FailureReport,
                                ShortDescription = $"Volvió con una falla (préstamo #{loan.Id})",
                                FailureDescription = description,
                                Preority = FailurePreority.Media
                            });
                            requestId ??= asset.RequestId;
                        }
                        parts.Add($"{AssetName(asset)} con problema: «{description}»" + (asset.RequestId is { } r ? $" (reporte #{r})" : ""));
                    }
                    else
                    {
                        parts.Add(AssetName(asset));
                    }
                }
                loan.Events.Add(LoanService.Event(LoanEventType.Returned, user, string.Join(", ", parts), requestId: requestId));
            }
            await context.SaveChangesAsync();

            // Préstamos que quedaron sin nada afuera: devueltos
            foreach (var loan in assets.Select(a => a.Loan).Distinct())
            {
                var stillOut = await context.LoanAssets.AnyAsync(a => a.LoanId == loan.Id && a.DeliveredAt != null && a.ReturnedAt == null);
                if (!stillOut && loan.Status == LoanStatus.Busy)
                {
                    loan.Status = LoanStatus.Returned;
                    loan.Events.Add(LoanService.Event(LoanEventType.Completed, user, null));
                }
            }
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> SwapAsync(SwapAssetDto swap)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);

            // En fila: que no se cambie dos veces la misma ni se use el mismo reemplazo en dos préstamos
            await using var transaction = await LoanLocks.BeginAsync(context);
            var locked = await context.LoanAssets.Where(a => a.Id == swap.LoanAssetId)
                .Select(a => new { a.LoanId, IsNetbook = a.NetbookId != null })
                .FirstOrDefaultAsync();
            if (locked is not null)
            {
                await LoanLocks.LockLoansAsync(context, [locked.LoanId]);
                if (locked.IsNetbook)
                    await LoanLocks.LockNetbooksAsync(context);
                else
                    await LoanLocks.LockItemsAsync(context, [swap.ReplacementId]);
            }

            var asset = await context.LoanAssets
                .Include(a => a.Loan)
                .Include(a => a.Netbook)
                .Include(a => a.Item)
                .FirstOrDefaultAsync(a => a.Id == swap.LoanAssetId && a.DeliveredAt != null && a.ReturnedAt == null);
            if (asset is null)
                return OperationResult.Fail("Esa netbook u objeto ya no está prestado.");
            var loan = asset.Loan;
            if (!await CanManageLoan(user, loan))
                return OperationResult.Fail("No gestionás este préstamo.");

            var isNetbook = asset.NetbookId is not null;
            if (!isNetbook && swap.Reason is LoanReturnReason.NoBattery or LoanReturnReason.MissingProgram)
                return OperationResult.Fail("Ese motivo es solo para netbooks.");
            if (swap.Reason == LoanReturnReason.Normal)
                return OperationResult.Fail("Elegí el motivo del cambio.");
            if (swap.Reason == LoanReturnReason.MissingProgram && string.IsNullOrWhiteSpace(swap.ProgramName))
                return OperationResult.Fail("Indicá qué programa falta.");
            if (swap.Reason is LoanReturnReason.Failure or LoanReturnReason.Other && string.IsNullOrWhiteSpace(swap.Note))
                return OperationResult.Fail(swap.Reason == LoanReturnReason.Failure ? "Describí la falla." : "Contá el motivo del cambio.");

            var replacementNames = await AvailableNames(loan.Type, new List<int> { swap.ReplacementId }, user);
            if (replacementNames is null)
                return OperationResult.Fail("La elegida para el reemplazo no está disponible.");

            var now = DateTime.Now;
            if (!isNetbook)
            {
                var checkStart = EffectiveStart(loan.RequiredDate, loan.StartTime, loan.FinishTime, now);
                if (await CheckItemReservationsAsync(loan.RequiredDate, checkStart, loan.FinishTime, [swap.ReplacementId], replacementNames, loan.Id) is { } conflict)
                    return conflict;
            }

            // Solicitud que corresponde al motivo: instalación del programa o reporte de fallo
            int? requestId = null;
            if (isNetbook && swap.Reason == LoanReturnReason.MissingProgram)
                requestId = await requests.CreateComputerRequestAsync(asset.NetbookId!.Value, loan.ProfessorId, new ComputerRequestDto
                {
                    Type = TypeRequest.ProgramInstallation,
                    ShortDescription = $"Falta {swap.ProgramName!.Trim()} (préstamo #{loan.Id})",
                    NameProgram = swap.ProgramName.Trim()
                });
            else if (isNetbook && swap.Reason == LoanReturnReason.Failure)
                requestId = await requests.CreateComputerRequestAsync(asset.NetbookId!.Value, loan.ProfessorId, new ComputerRequestDto
                {
                    Type = TypeRequest.FailureReport,
                    ShortDescription = $"Falla durante un préstamo (préstamo #{loan.Id})",
                    FailureDescription = swap.Note!.Trim(),
                    Preority = FailurePreority.Media
                });

            asset.ReturnedAt = now;
            asset.ReturnReason = swap.Reason;
            asset.ReturnNote = swap.Reason == LoanReturnReason.MissingProgram ? swap.ProgramName!.Trim() : swap.Note?.Trim();
            asset.WasSwapped = true;
            asset.RequestId = requestId;
            context.LoanAssets.Add(isNetbook
                ? new LoanAsset { LoanId = loan.Id, NetbookId = swap.ReplacementId, DeliveredAt = now }
                : new LoanAsset { LoanId = loan.Id, ItemId = swap.ReplacementId, DeliveredAt = now });

            var reason = swap.Reason.GetDisplayName()
                + (swap.Reason == LoanReturnReason.MissingProgram ? $": {swap.ProgramName!.Trim()}" : "")
                + (!string.IsNullOrWhiteSpace(swap.Note) && swap.Reason != LoanReturnReason.MissingProgram ? $": «{swap.Note.Trim()}»" : "")
                + (requestId is { } id ? $" (solicitud #{id})" : "");
            context.LoanEvents.Add(LoanService.Event(LoanEventType.Swapped, user,
                $"{AssetName(asset)} → {replacementNames[swap.ReplacementId]} · {reason}", loan.Id, requestId));
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> MarkNotPickedUpAsync(int loanId)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);

            // En fila con la entrega: que no se marque como no retirada mientras se está entregando
            await using var transaction = await LoanLocks.BeginAsync(context);
            await LoanLocks.LockLoansAsync(context, [loanId]);

            var loan = await context.Loans.FirstOrDefaultAsync(l => l.Id == loanId);
            if (loan is null)
                return OperationResult.Fail("El préstamo ya no existe.");
            if (!await CanManageLoan(user, loan))
                return OperationResult.Fail("No gestionás este préstamo.");
            if (loan.Status != LoanStatus.Pending)
                return OperationResult.Fail("Solo se marcan como no retiradas las reservas sin entregar.");

            loan.Status = LoanStatus.NotPickedUp;
            context.LoanEvents.Add(LoanService.Event(LoanEventType.NotPickedUp, user, null, loanId));
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return OperationResult.Ok();
        }

        public async Task<List<NetbookStatusDto>> GetNetbooksStatusAsync()
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            if (!user.ManagesNetbooks)
                return new();

            var netbooks = await context.Computers.OfType<Netbook>().AsNoTracking()
                .OrderBy(n => n.DeviceName)
                .ProjectToType<NetbookStatusDto>(mapper.Config)
                .ToListAsync();

            // Las que están afuera: una consulta para todas (no una por netbook)
            var byNetbook = (await context.LoanAssets.AsNoTracking()
                    .Where(a => a.NetbookId != null && a.DeliveredAt != null && a.ReturnedAt == null)
                    .ProjectToType<OutAssetDto>(mapper.Config)
                    .ToListAsync())
                .GroupBy(a => a.NetbookId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var netbook in netbooks)
            {
                if (!byNetbook.TryGetValue(netbook.Id, out var loanAsset))
                    continue;
                netbook.OutLoanId = loanAsset.LoanId;
                netbook.OutProfessorName = loanAsset.ProfessorName;
                netbook.OutSchoolGrade = loanAsset.SchoolGrade;
                netbook.OutDate = loanAsset.RequiredDate;
                netbook.OutUntil = loanAsset.FinishTime;
                netbook.IsOverdue = LoanService.IsPast(loanAsset.RequiredDate, loanAsset.FinishTime);
            }
            return netbooks;
        }

        public async Task<List<NetbookHistoryDto>> GetNetbookHistoryAsync(int netbookId)
        {
            var user = await LoanUser.FromAsync(authenticationStateProvider);
            if (!user.ManagesNetbooks)
                return new();

            return await context.LoanAssets.AsNoTracking()
                .Where(a => a.NetbookId == netbookId && a.DeliveredAt != null)
                .OrderByDescending(a => a.DeliveredAt)
                .ProjectToType<NetbookHistoryDto>(mapper.Config)
                .ToListAsync();
        }

        public async Task<List<PersonOptionDto>> GetProfessorsAsync() =>
            await context.People.OfType<Professor>().AsNoTracking()
                .OrderBy(p => p.Surname).ThenBy(p => p.Name)
                .ProjectToType<PersonOptionDto>(mapper.Config)
                .ToListAsync();

        // ---------- Auxiliares ----------

        private static bool CanManage(LoanUser user, TypeLoan type) =>
            type == TypeLoan.NetbookLoan ? user.ManagesNetbooks : user.IsEmatp;

        private async Task<bool> CanManageLoan(LoanUser user, Loan loan)
        {
            if (loan.Type == TypeLoan.NetbookLoan)
                return user.ManagesNetbooks;
            var orientations = await context.LoanAssets
                .Where(a => a.LoanId == loan.Id && a.Item != null)
                .Select(a => a.Item!.OrientationId)
                .ToListAsync();
            return user.CanManageItems(orientations);
        }

        /// <summary>
        /// Nombres de las netbooks u objetos elegidos si todos están disponibles ahora (no están afuera;
        /// las netbooks, además, sin fallas; los objetos, del depósito del EMATP). Null si alguno no.
        /// </summary>
        private async Task<Dictionary<int, string>?> AvailableNames(TypeLoan type, List<int> ids, LoanUser user)
        {
            Dictionary<int, string> names;
            if (type == TypeLoan.NetbookLoan)
                names = await context.Computers.OfType<Netbook>()
                    .Where(n => ids.Contains(n.Id) && n.Status == ComputerStatus.Operativo
                        && !n.LoanAssets.Any(a => a.DeliveredAt != null && a.ReturnedAt == null))
                    .ToDictionaryAsync(n => n.Id, n => n.DeviceName ?? $"#{n.Id}");
            else
            {
                var depot = user.DepotOrientationId;
                names = await context.Items.OfType<ReturnableItem>()
                    .Where(i => ids.Contains(i.Id) && (depot == null || i.OrientationId == null || i.OrientationId == depot)
                        && !i.LoanAssets.Any(a => a.DeliveredAt != null && a.ReturnedAt == null))
                    .ToDictionaryAsync(i => i.Id, i => $"{i.Name} ({i.Code})");
            }
            return names.Count == ids.Count ? names : null;
        }

        private static TimeOnly EffectiveStart(DateOnly date, TimeOnly start, TimeOnly finish, DateTime now)
        {
            if (date != DateOnly.FromDateTime(now))
                return start;
            var current = new TimeOnly(now.Hour, now.Minute);
            return current < finish ? current : start;
        }

        /// <summary>
        /// Comprueba que haya suficientes netbooks sin comprometer por otras reservas en ese horario.
        /// </summary>
        private async Task<OperationResult?> CheckNetbookReservationsAsync(
            DateOnly date, TimeOnly start, TimeOnly finish, int requestedCount, int? excludeLoanId = null)
        {
            var total = await context.Computers.OfType<Netbook>()
                .CountAsync(n => n.Status == ComputerStatus.Operativo);
            var reserved = await context.Loans.OfType<NetbookLoan>()
                .Where(l => l.Status == LoanStatus.Pending && l.RequiredDate == date
                    && l.StartTime < finish && start < l.FinishTime
                    && (excludeLoanId == null || l.Id != excludeLoanId))
                .SumAsync(l => l.Quantity ?? 0);
            var stillOut = await context.LoanAssets
                .Where(LoanService.StillOutAt(date, start))
                .CountAsync(a => a.NetbookId != null && a.Netbook!.Status == ComputerStatus.Operativo);
            var free = Math.Max(0, total - reserved - stillOut);
            if (requestedCount > free)
                return OperationResult.Fail(free == 0
                    ? "Las netbooks libres ya están comprometidas en reservas para ese horario."
                    : $"En ese horario solo quedan {free} netbooks sin reservar (el resto tiene reserva).");
            return null;
        }

        /// <summary>
        /// Comprueba que ninguno de los objetos elegidos esté reservado por otro préstamo en ese horario.
        /// </summary>
        private async Task<OperationResult?> CheckItemReservationsAsync(
            DateOnly date, TimeOnly start, TimeOnly finish, List<int> itemIds, Dictionary<int, string> names, int? excludeLoanId = null)
        {
            if (itemIds.Count == 0)
                return null;
            var reservedIds = await context.LoanAssets
                .Where(a => a.ItemId != null && itemIds.Contains(a.ItemId.Value)
                    && a.DeliveredAt == null && a.Loan.Status == LoanStatus.Pending
                    && a.Loan.RequiredDate == date && a.Loan.StartTime < finish && start < a.Loan.FinishTime
                    && (excludeLoanId == null || a.LoanId != excludeLoanId))
                .Select(a => a.ItemId!.Value)
                .Distinct()
                .ToListAsync();
            if (reservedIds.Count > 0)
                return OperationResult.Fail("Alguno de los objetos tiene reserva en ese horario: "
                    + string.Join(", ", reservedIds.Select(id => names[id])));
            return null;
        }

        private static string JoinNames(List<int> ids, Dictionary<int, string> names) =>
            string.Join(", ", ids.Select(id => names[id]));

        private static string AssetName(LoanAsset asset) =>
            asset.Netbook?.DeviceName ?? (asset.Item is { } item ? $"{item.Name} ({item.Code})" : $"#{asset.Id}");
    }
}
