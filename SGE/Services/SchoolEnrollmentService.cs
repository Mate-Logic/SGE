using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models;
using SGE.Data.Models.People;
using SGE.Data.Models.Personal;
using SGE.Shared;

namespace SGE.Services
{
    public interface ISchoolEnrollmentService
    {
        Task<List<SchoolYearOptionDto>> GetSchoolYearsAsync();
        Task<List<DivisionOptionDto>> GetDivisionOptionsAsync();
        Task<List<DivisionAreaOptionDto>> GetDivisionAreaOptionsAsync();
        Task<List<DivisionManagementDto>> GetDivisionsAsync();
        Task<List<PreceptorOptionDto>> GetPreceptorsAsync();
        Task<List<DivisionPreceptorAssignmentDto>> GetAssignmentHistoryAsync(int divisionId);
        Task<OperationResult> CreateSchoolYearAsync(int number);
        Task<OperationResult> DeleteSchoolYearAsync(int id);
        Task<OperationResult> CreateDivisionAsync(int schoolYearId, string name, string titularPreceptorId, int areaId, TypeShifts shift);
        Task<OperationResult> ConfigureDivisionAsync(int divisionId, int areaId, TypeShifts shift);
        Task<OperationResult> RenameDivisionAsync(int id, string name);
        Task<OperationResult> DeleteDivisionAsync(int id);
        Task<OperationResult> AssignTitularAsync(int divisionId, string preceptorId, DateOnly startDate);
        Task<OperationResult> AssignSubstituteAsync(int divisionId, string preceptorId, DateOnly startDate);
        Task<OperationResult> EndSubstituteAsync(int assignmentId, DateOnly endDate);
    }

    public class SchoolEnrollmentService(SGEDbContext context, IMapper mapper) : ISchoolEnrollmentService
    {
        private const int MaxSchoolYear = 10;
        private const int MaxDivisionNameLength = 10;

        public Task<List<SchoolYearOptionDto>> GetSchoolYearsAsync() =>
            context.SchoolYears.AsNoTracking()
                .OrderBy(y => y.Number)
                .ProjectToType<SchoolYearOptionDto>(mapper.Config)
                .ToListAsync();

        public Task<List<DivisionOptionDto>> GetDivisionOptionsAsync() =>
            context.Divisions.AsNoTracking()
                .OrderBy(d => d.SchoolYear.Number).ThenBy(d => d.Name)
                .ProjectToType<DivisionOptionDto>(mapper.Config)
                .ToListAsync();

        public Task<List<DivisionAreaOptionDto>> GetDivisionAreaOptionsAsync() =>
            context.Areas.AsNoTracking()
                .OrderBy(a => a.Name)
                .ProjectToType<DivisionAreaOptionDto>(mapper.Config)
                .ToListAsync();

        public Task<List<DivisionManagementDto>> GetDivisionsAsync() =>
            context.Divisions.AsNoTracking()
                .OrderBy(d => d.SchoolYear.Number).ThenBy(d => d.Name)
                .ProjectToType<DivisionManagementDto>(mapper.Config)
                .ToListAsync();

        public Task<List<PreceptorOptionDto>> GetPreceptorsAsync()
        {
            var preceptors =
                from person in context.People.OfType<Preceptor>().AsNoTracking()
                join userRole in context.UserRoles.AsNoTracking() on person.PersonId equals userRole.UserId
                join role in context.Roles.AsNoTracking() on userRole.RoleId equals role.Id
                where role.Name == AppRoles.Preceptor
                orderby person.Surname, person.Name
                select person;

            return preceptors.ProjectToType<PreceptorOptionDto>(mapper.Config).ToListAsync();
        }

        public Task<List<DivisionPreceptorAssignmentDto>> GetAssignmentHistoryAsync(int divisionId) =>
            context.DivisionPreceptorAssignments.AsNoTracking()
                .Where(a => a.DivisionId == divisionId)
                .OrderByDescending(a => a.StartDate).ThenByDescending(a => a.Id)
                .ProjectToType<DivisionPreceptorAssignmentDto>(mapper.Config)
                .ToListAsync();

        public async Task<OperationResult> CreateSchoolYearAsync(int number)
        {
            if (number < 1 || number > MaxSchoolYear)
                return OperationResult.Fail($"El año tiene que estar entre 1.º y {MaxSchoolYear}.º.");
            if (await context.SchoolYears.AnyAsync(y => y.Number == number))
                return OperationResult.Fail($"El {number}.º año ya está cargado.");

            context.SchoolYears.Add(new SchoolYear { Number = number });
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> DeleteSchoolYearAsync(int id)
        {
            var year = await context.SchoolYears.FindAsync(id);
            if (year is null) return OperationResult.Fail("El año ya no existe.");
            if (await context.Divisions.AnyAsync(d => d.SchoolYearId == id))
                return OperationResult.Fail("No se puede eliminar el año mientras tenga divisiones.");
            if (await context.People.OfType<Student>().AnyAsync(s => s.SchoolYearId == id))
                return OperationResult.Fail("No se puede eliminar el año mientras haya estudiantes asignados.");

            context.SchoolYears.Remove(year);
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> CreateDivisionAsync(
            int schoolYearId,
            string name,
            string titularPreceptorId,
            int areaId,
            TypeShifts shift)
        {
            var clean = CleanDivisionName(name);
            if (ValidateDivisionName(clean) is { } invalid) return invalid;
            if (!await context.SchoolYears.AnyAsync(y => y.Id == schoolYearId))
                return OperationResult.Fail("El año seleccionado ya no existe.");
            if (!await IsValidDivisionConfigurationAsync(areaId, shift))
                return OperationResult.Fail("Elegí un salón y un turno válidos.");
            if (!await IsPreceptorAsync(titularPreceptorId))
                return OperationResult.Fail("Elegí un preceptor titular válido.");
            if (await DivisionNameExistsAsync(schoolYearId, clean, exceptId: null))
                return OperationResult.Fail($"La división «{clean}» ya existe en ese año.");

            var division = new Division
            {
                SchoolYearId = schoolYearId,
                Name = clean,
                AreaId = areaId,
                Shift = shift
            };
            context.Divisions.Add(division);
            context.DivisionPreceptorAssignments.Add(new DivisionPreceptorAssignment
            {
                Division = division,
                PreceptorId = titularPreceptorId,
                Role = DivisionPreceptorRole.Titular,
                StartDate = DateOnly.FromDateTime(DateTime.Today)
            });
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> ConfigureDivisionAsync(int divisionId, int areaId, TypeShifts shift)
        {
            if (!await IsValidDivisionConfigurationAsync(areaId, shift))
                return OperationResult.Fail("Elegí un salón y un turno válidos.");

            var division = await context.Divisions.FindAsync(divisionId);
            if (division is null) return OperationResult.Fail("La división ya no existe.");

            division.AreaId = areaId;
            division.Shift = shift;
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> RenameDivisionAsync(int id, string name)
        {
            var clean = CleanDivisionName(name);
            if (ValidateDivisionName(clean) is { } invalid) return invalid;

            var division = await context.Divisions.FindAsync(id);
            if (division is null) return OperationResult.Fail("La división ya no existe.");
            if (await DivisionNameExistsAsync(division.SchoolYearId, clean, id))
                return OperationResult.Fail($"La división «{clean}» ya existe en ese año.");

            division.Name = clean;
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> DeleteDivisionAsync(int id)
        {
            var division = await context.Divisions.FindAsync(id);
            if (division is null) return OperationResult.Fail("La división ya no existe.");
            if (await context.People.OfType<Student>().AnyAsync(s => s.DivisionId == id))
                return OperationResult.Fail("No se puede eliminar la división mientras haya estudiantes asignados.");
            if (await context.DivisionPreceptorAssignments.AnyAsync(a => a.DivisionId == id))
                return OperationResult.Fail("La división tiene asignaciones de preceptoría históricas; no se puede eliminar para conservar el historial.");

            context.Divisions.Remove(division);
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> AssignTitularAsync(int divisionId, string preceptorId, DateOnly startDate)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (startDate > today)
                return OperationResult.Fail("La fecha de inicio del titular no puede ser futura.");
            if (!await context.Divisions.AnyAsync(d => d.Id == divisionId))
                return OperationResult.Fail("La división ya no existe.");
            if (!await IsPreceptorAsync(preceptorId))
                return OperationResult.Fail("Elegí un preceptor con el rol de preceptor.");

            var current = await context.DivisionPreceptorAssignments
                .Where(a => a.DivisionId == divisionId
                    && a.Role == DivisionPreceptorRole.Titular
                    && a.EndDate == null)
                .OrderByDescending(a => a.StartDate)
                .FirstOrDefaultAsync();
            if (current?.PreceptorId == preceptorId)
                return OperationResult.Ok();
            if (current is not null)
            {
                if (startDate < current.StartDate)
                    return OperationResult.Fail("La nueva titularidad debe empezar después del inicio de la titular actual.");
                if (startDate == current.StartDate)
                {
                    current.PreceptorId = preceptorId;
                    await context.SaveChangesAsync();
                    return OperationResult.Ok();
                }
                current.EndDate = startDate.AddDays(-1);
            }

            context.DivisionPreceptorAssignments.Add(new DivisionPreceptorAssignment
            {
                DivisionId = divisionId,
                PreceptorId = preceptorId,
                Role = DivisionPreceptorRole.Titular,
                StartDate = startDate
            });
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> AssignSubstituteAsync(int divisionId, string preceptorId, DateOnly startDate)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (startDate > today)
                return OperationResult.Fail("La fecha de inicio de la suplencia no puede ser futura.");
            if (!await context.Divisions.AnyAsync(d => d.Id == divisionId))
                return OperationResult.Fail("La división ya no existe.");
            if (!await IsPreceptorAsync(preceptorId))
                return OperationResult.Fail("Elegí un preceptor con el rol de preceptor.");

            var overlaps = await context.DivisionPreceptorAssignments.AnyAsync(a =>
                a.DivisionId == divisionId
                && a.Role == DivisionPreceptorRole.Suplente
                && (a.EndDate == null || a.EndDate >= startDate));
            if (overlaps)
                return OperationResult.Fail("Ya hay una suplencia asignada durante ese período.");

            context.DivisionPreceptorAssignments.Add(new DivisionPreceptorAssignment
            {
                DivisionId = divisionId,
                PreceptorId = preceptorId,
                Role = DivisionPreceptorRole.Suplente,
                StartDate = startDate
            });
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> EndSubstituteAsync(int assignmentId, DateOnly endDate)
        {
            var assignment = await context.DivisionPreceptorAssignments
                .SingleOrDefaultAsync(a => a.Id == assignmentId && a.Role == DivisionPreceptorRole.Suplente);
            if (assignment is null) return OperationResult.Fail("La suplencia ya no existe.");
            if (assignment.EndDate is not null)
                return OperationResult.Fail("La suplencia ya tiene fecha de finalización.");
            if (endDate < assignment.StartDate)
                return OperationResult.Fail("La fecha de fin no puede ser anterior al inicio de la suplencia.");
            if (endDate > DateOnly.FromDateTime(DateTime.Today))
                return OperationResult.Fail("La fecha de finalización no puede ser futura.");

            assignment.EndDate = endDate;
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        private Task<bool> IsPreceptorAsync(string preceptorId) =>
            (from person in context.People.OfType<Preceptor>()
             join userRole in context.UserRoles on person.PersonId equals userRole.UserId
             join role in context.Roles on userRole.RoleId equals role.Id
             where person.PersonId == preceptorId && role.Name == AppRoles.Preceptor
             select person.PersonId).AnyAsync();

        private async Task<bool> IsValidDivisionConfigurationAsync(int areaId, TypeShifts shift) =>
            Enum.IsDefined(shift) && await context.Areas.AnyAsync(a => a.Id == areaId);

        private Task<bool> DivisionNameExistsAsync(int schoolYearId, string name, int? exceptId) =>
            context.Divisions.AnyAsync(d => d.SchoolYearId == schoolYearId
                && d.Name == name
                && (exceptId == null || d.Id != exceptId));

        private static string CleanDivisionName(string? name) => (name ?? string.Empty).Trim().ToUpperInvariant();

        private static OperationResult? ValidateDivisionName(string name)
        {
            if (name.Length == 0) return OperationResult.Fail("Ingresá el nombre de la división.");
            if (name.Length > MaxDivisionNameLength)
                return OperationResult.Fail($"El nombre de la división puede tener hasta {MaxDivisionNameLength} caracteres.");
            return null;
        }
    }
}
