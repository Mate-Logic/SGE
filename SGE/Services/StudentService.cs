using System.Security.Claims;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.People;
using SGE.Data.Models.Personal;
using SGE.Shared;

namespace SGE.Services
{
    public interface IStudentService
    {
        /// <summary>
        /// Busca entre todos los estudiantes de la escuela. El texto puede ser el DNI (o parte), el
        /// nombre, el apellido o ambos en cualquier orden («Juan Pérez», «Pérez, Juan»); se puede
        /// combinar con el año y la división.
        /// </summary>
        Task<List<StudentSearchItemDto>> SearchAsync(string? text, int? schoolYearId, int? divisionId);

        /// <summary>Datos del estudiante, su curso y sus responsables.</summary>
        Task<StudentDetailsDto?> GetDetailsAsync(string studentId);

        /// <summary>Qué pasa con un DNI al agregarlo como responsable del estudiante.</summary>
        Task<ResponsibleLookupDto?> LookupResponsibleAsync(string studentId, string dni);

        /// <summary>
        /// Vincula un responsable con el estudiante. Si el DNI no tiene cuenta, la crea con el rol
        /// Responsable (la contraseña inicial es el DNI); si ya es responsable, actualiza sus datos.
        /// </summary>
        Task<OperationResult> AddResponsibleAsync(string studentId, ResponsibleFormDto form);

        /// <summary>Cambia los datos de contacto del responsable y su nivel y vínculo con el estudiante.</summary>
        Task<OperationResult> UpdateResponsibleAsync(string studentId, string responsibleId, ResponsibleFormDto form);

        /// <summary>Quita el vínculo. La cuenta del responsable se conserva.</summary>
        Task<OperationResult> RemoveResponsibleAsync(string studentId, string responsibleId);
    }

    /// <summary>
    /// Buscador de estudiantes de los preceptores. Todos los preceptores ven a todos los estudiantes;
    /// solo el preceptor titular de la división de un estudiante, o el suplente mientras dura la
    /// suplencia, puede cargar y modificar sus responsables.
    /// </summary>
    public class StudentService(
        SGEDbContext context,
        IMapper mapper,
        IUserAccountService userAccounts,
        AuthenticationStateProvider authenticationStateProvider,
        ILogger<StudentService> logger) : IStudentService
    {
        private const int MaxSearchTerms = 6;
        private const string NotInCharge = "Solo el preceptor titular o el suplente de la división pueden modificar los responsables de este estudiante.";

        public async Task<List<StudentSearchItemDto>> SearchAsync(string? text, int? schoolYearId, int? divisionId)
        {
            var students = context.People.OfType<Student>().AsNoTracking();
            if (schoolYearId is { } yearId)
                students = students.Where(s => s.SchoolYearId == yearId);
            if (divisionId is { } division)
                students = students.Where(s => s.DivisionId == division);

            // Cada palabra tiene que aparecer en el DNI o en el nombre o apellido: así da igual el orden
            foreach (var term in SplitTerms(text))
            {
                var document = DocumentNumber.Normalize(term);
                if (document.Length > 0 && document.All(char.IsAsciiDigit))
                    students = students.Where(s => context.Users.Any(u => u.Id == s.PersonId && u.UserName!.Contains(document)));
                else
                    students = students.Where(s => s.Name!.Contains(term) || s.Surname!.Contains(term));
            }

            var results = await students
                .OrderBy(s => s.Surname).ThenBy(s => s.Name)
                .ProjectToType<StudentSearchItemDto>(mapper.Config)
                .ToListAsync();

            var documents = await GetDocumentsAsync(results.Select(r => r.Id));
            foreach (var student in results)
                student.Dni = documents.GetValueOrDefault(student.Id);
            return results;
        }

        public async Task<StudentDetailsDto?> GetDetailsAsync(string studentId)
        {
            var details = await context.People.OfType<Student>().AsNoTracking()
                .Where(s => s.PersonId == studentId)
                .ProjectToType<StudentDetailsDto>(mapper.Config)
                .SingleOrDefaultAsync();
            if (details is null) return null;

            var documents = await GetDocumentsAsync(details.Responsibles.Select(r => r.Id).Append(details.Id));
            details.Dni = documents.GetValueOrDefault(details.Id);
            foreach (var responsible in details.Responsibles)
                responsible.Dni = documents.GetValueOrDefault(responsible.Id);

            details.CanManageResponsibles = await GetUserIdAsync() is { } userId
                && await IsInChargeAsync(userId, studentId);
            return details;
        }

        public async Task<ResponsibleLookupDto?> LookupResponsibleAsync(string studentId, string dni)
        {
            if (!await CurrentUserIsInChargeAsync(studentId)) return null;

            var userId = await FindUserIdAsync(dni);
            if (userId is null)
                return new ResponsibleLookupDto { Status = ResponsibleLookupStatus.New };

            var responsible = await context.People.OfType<Responsible>().AsNoTracking()
                .Where(r => r.PersonId == userId)
                .ProjectToType<ResponsibleLookupDto>(mapper.Config)
                .SingleOrDefaultAsync();
            if (responsible is null)
                return new ResponsibleLookupDto { Status = ResponsibleLookupStatus.OtherRole };

            responsible.Status = await IsLinkedAsync(studentId, userId)
                ? ResponsibleLookupStatus.AlreadyLinked
                : ResponsibleLookupStatus.Existing;
            return responsible;
        }

        public async Task<OperationResult> AddResponsibleAsync(string studentId, ResponsibleFormDto form)
        {
            if (!await CurrentUserIsInChargeAsync(studentId)) return OperationResult.Fail(NotInCharge);

            form.Dni = DocumentNumber.Normalize(form.Dni);
            var account = mapper.Map<UserFormDto>(form);
            account.FunctionalRole = AppRoles.Responsable;

            var userId = await FindUserIdAsync(form.Dni);
            if (userId is not null)
            {
                // Ya tiene cuenta (por ejemplo, es responsable de un hermano): se lo vincula y se
                // guardan los datos de contacto que se hayan corregido
                if (!await context.People.OfType<Responsible>().AnyAsync(r => r.PersonId == userId))
                    return OperationResult.Fail($"El DNI {form.Dni} es de una cuenta con otro rol: no puede ser responsable.");
                if (await IsLinkedAsync(studentId, userId))
                    return OperationResult.Fail("Ya es responsable de este estudiante.");

                account.Id = userId;
                var linked = await userAccounts.UpdateResponsibleAsync(account, () => AddLinkAsync(studentId, userId, form));
                return linked.Succeeded ? OperationResult.Ok() : OperationResult.Fail(linked.Error ?? "No se pudo vincular al responsable.");
            }

            var created = await userAccounts.CreateUserAsync(account, newId => AddLinkAsync(studentId, newId, form));
            if (created.Succeeded)
                logger.LogInformation("Responsable {Dni} creado y vinculado con el estudiante {StudentId}.", form.Dni, studentId);
            return created.Succeeded ? OperationResult.Ok() : OperationResult.Fail(created.Error ?? "No se pudo crear el responsable.");
        }

        public async Task<OperationResult> UpdateResponsibleAsync(string studentId, string responsibleId, ResponsibleFormDto form)
        {
            if (!await CurrentUserIsInChargeAsync(studentId)) return OperationResult.Fail(NotInCharge);
            if (!await IsLinkedAsync(studentId, responsibleId))
                return OperationResult.Fail("Ya no es responsable de este estudiante.");

            var account = mapper.Map<UserFormDto>(form);
            account.Id = responsibleId;
            var updated = await userAccounts.UpdateResponsibleAsync(account, () =>
                context.StudentResponsibles
                    .Where(l => l.StudentId == studentId && l.ResponsibleId == responsibleId)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(l => l.Level, form.Level)
                        .SetProperty(l => l.Relationship, form.Relationship)));
            return updated.Succeeded ? OperationResult.Ok() : OperationResult.Fail(updated.Error ?? "No se pudo guardar el responsable.");
        }

        public async Task<OperationResult> RemoveResponsibleAsync(string studentId, string responsibleId)
        {
            if (!await CurrentUserIsInChargeAsync(studentId)) return OperationResult.Fail(NotInCharge);

            var removed = await context.StudentResponsibles
                .Where(l => l.StudentId == studentId && l.ResponsibleId == responsibleId)
                .ExecuteDeleteAsync();
            return removed > 0 ? OperationResult.Ok() : OperationResult.Fail("Ya no era responsable de este estudiante.");
        }

        // ---------- Auxiliares ----------

        private static IEnumerable<string> SplitTerms(string? text) =>
            (text ?? string.Empty)
                .Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(MaxSearchTerms);

        /// <summary>DNI (usuario de la cuenta) de cada persona, en una sola consulta.</summary>
        private async Task<Dictionary<string, string?>> GetDocumentsAsync(IEnumerable<string> personIds)
        {
            var ids = personIds.Distinct().ToList();
            if (ids.Count == 0) return new();
            return await context.Users.AsNoTracking()
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName);
        }

        private Task<string?> FindUserIdAsync(string dni)
        {
            var normalized = DocumentNumber.Normalize(dni);
            return context.Users.AsNoTracking()
                .Where(u => u.UserName == normalized)
                .Select(u => u.Id)
                .SingleOrDefaultAsync();
        }

        private Task<bool> IsLinkedAsync(string studentId, string responsibleId) =>
            context.StudentResponsibles.AnyAsync(l => l.StudentId == studentId && l.ResponsibleId == responsibleId);

        private async Task AddLinkAsync(string studentId, string responsibleId, ResponsibleFormDto form)
        {
            var link = mapper.Map<StudentResponsible>(form);
            link.StudentId = studentId;
            link.ResponsibleId = responsibleId;
            context.StudentResponsibles.Add(link);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Si la persona está hoy a cargo de la división del estudiante: como titular o como suplente
        /// mientras la suplencia no tenga fecha de fin.
        /// </summary>
        private Task<bool> IsInChargeAsync(string preceptorId, string studentId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            return context.People.OfType<Student>().AnyAsync(s => s.PersonId == studentId
                && s.Division != null
                && s.Division.PreceptorAssignments.Any(a => a.PreceptorId == preceptorId
                    && a.StartDate <= today
                    && a.EndDate == null));
        }

        private async Task<bool> CurrentUserIsInChargeAsync(string studentId) =>
            await GetUserIdAsync() is { } userId && await IsInChargeAsync(userId, studentId);

        private async Task<string?> GetUserIdAsync()
        {
            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            return authState.User.IsInRole(AppRoles.Preceptor)
                ? authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                : null;
        }
    }
}
