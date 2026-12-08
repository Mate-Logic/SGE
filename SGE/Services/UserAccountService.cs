using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.Identity;
using SGE.Data.Models.People;
using SGE.Data.Models.Personal;
using SGE.Shared;

namespace SGE.Services
{
    public record AccountResult(bool Succeeded, string? Error = null)
    {
        public static AccountResult Ok() => new(true);
        public static AccountResult Fail(string error) => new(false, error);
    }

    public interface IUserAccountService
    {
        Task<bool> AnyUserExistsAsync();
        Task<List<UserDto>> GetUsersAsync();
        /// <summary>
        /// Crea la cuenta y su Person. <paramref name="afterCreate"/> recibe el Id del usuario nuevo y
        /// corre dentro de la misma transacción (por ejemplo, para vincular un responsable con un estudiante).
        /// </summary>
        Task<AccountResult> CreateUserAsync(UserFormDto model, Func<string, Task>? afterCreate = null);
        Task<AccountResult> UpdateUserAsync(UserFormDto model, string currentUserId);
        /// <summary>
        /// Actualiza nombre, apellido, correo y celular de una cuenta con rol Responsable (el DNI y el rol no
        /// cambian). <paramref name="afterUpdate"/> corre dentro de la misma transacción.
        /// </summary>
        Task<AccountResult> UpdateResponsibleAsync(UserFormDto model, Func<Task>? afterUpdate = null);
        Task<AccountResult> ResetPasswordAsync(string userId);
        Task<AccountResult> SetLockedAsync(string userId, bool locked, string currentUserId);
        Task<AccountResult> DeleteUserAsync(string userId, string currentUserId);
        Task<AccountResult> CreateInitialAdminAsync(InitialAdminDto model);
    }

    /// <summary>
    /// Gestión de cuentas locales (sin servicios externos). Cada usuario con rol funcional tiene una
    /// Person con el mismo Id, que es la que usan préstamos, solicitudes, asistencias, etc.
    /// </summary>
    public class UserAccountService(
        SGEDbContext context,
        UserManager<ApplicationUser> userManager,
        ISchoolSettingsService schoolSettings,
        ILogger<UserAccountService> logger) : IUserAccountService
    {
        private static readonly SemaphoreSlim SetupLock = new(1, 1);

        public Task<bool> AnyUserExistsAsync() => userManager.Users.AnyAsync();

        public async Task<List<UserDto>> GetUsersAsync()
        {
            // Solo las columnas que se muestran (no el hash de la contraseña ni los sellos de seguridad)
            var users = await userManager.Users.AsNoTracking()
                .OrderBy(u => u.Surname).ThenBy(u => u.Name)
                .Select(u => new { u.Id, u.UserName, u.Name, u.Surname, u.Email, u.LockoutEnd, u.MustChangePassword })
                .ToListAsync();

            var userRoles = await (from ur in context.UserRoles
                                   join r in context.Roles on ur.RoleId equals r.Id
                                   select new { ur.UserId, r.Name })
                                  .AsNoTracking()
                                  .ToListAsync();
            // Agrupados por usuario: evita recorrer la lista entera de roles por cada usuario
            var rolesByUser = userRoles.ToLookup(r => r.UserId, r => r.Name);

            // Datos de la persona (solo los tienen los usuarios con rol en la escuela)
            var people = await context.People.AsNoTracking()
                .Select(p => new { p.PersonId, p.CellPhoneNumber, p.EducationalEmail, p.BirthDate })
                .ToDictionaryAsync(p => p.PersonId);

            var students = await context.People.OfType<Student>().AsNoTracking()
                .Select(s => new
                {
                    s.PersonId,
                    Shift = s.Division != null ? s.Division.Shift : null,
                    s.SchoolYearId,
                    SchoolYear = s.SchoolYear != null ? s.SchoolYear.Number : (int?)null,
                    s.DivisionId,
                    Division = s.Division != null ? s.Division.Name : null,
                    s.OrientationId,
                    OrientationName = s.Orientation != null ? s.Orientation.Name : null
                })
                .ToDictionaryAsync(s => s.PersonId);

            var ematps = await context.People.OfType<EMATP>().AsNoTracking()
                .Select(e => new { e.PersonId, e.ManagesComputers, e.OrientationId, OrientationName = e.Orientation != null ? e.Orientation.Name : null })
                .ToDictionaryAsync(e => e.PersonId);

            var now = DateTimeOffset.UtcNow;
            return users.Select(u =>
            {
                var roles = rolesByUser[u.Id].ToList();
                var ematp = roles.Contains(AppRoles.Ematp) && ematps.TryGetValue(u.Id, out var e) ? e : null;
                var student = students.TryGetValue(u.Id, out var s) ? s : null;
                var person = people.GetValueOrDefault(u.Id);
                // Se arma a partir de varias consultas (usuario, roles, persona, estudiante y EMATP)
                return new UserDto
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    Name = u.Name,
                    Surname = u.Surname,
                    Email = u.Email,
                    CellPhoneNumber = person?.CellPhoneNumber,
                    BirthDate = person?.BirthDate,
                    EducationalEmail = person?.EducationalEmail,
                    FunctionalRole = roles.FirstOrDefault(r => r is not null && AppRoles.Funcionales.Contains(r)),
                    IsAdmin = roles.Contains(AppRoles.Administrador),
                    IsLocked = u.LockoutEnd.HasValue && u.LockoutEnd.Value > now,
                    MustChangePassword = u.MustChangePassword,
                    Shift = student?.Shift,
                    SchoolYearId = student?.SchoolYearId,
                    SchoolYear = student?.SchoolYear,
                    DivisionId = student?.DivisionId,
                    Division = student?.Division,
                    OrientationId = student?.OrientationId ?? ematp?.OrientationId,
                    OrientationName = student?.OrientationName ?? ematp?.OrientationName,
                    ManagesComputers = ematp?.ManagesComputers == true
                };
            }).ToList();
        }

        public async Task<AccountResult> CreateUserAsync(UserFormDto model, Func<string, Task>? afterCreate = null)
        {
            if (Validate(model) is { } invalid) return invalid;
            if (ValidateRole(model) is { } invalidRole) return invalidRole;
            if (await ValidateStudentAsync(model) is { } invalidStudent) return invalidStudent;
            if (await ValidateEducationalEmailAsync(model) is { } invalidEmail) return invalidEmail;
            if (string.IsNullOrWhiteSpace(model.FunctionalRole) && !model.IsAdmin)
                return AccountResult.Fail("Elegí un rol o marcá al usuario como administrador.");

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Name = model.Name.Trim(),
                Surname = model.Surname.Trim(),
                Email = NullIfEmpty(model.Email),
                MustChangePassword = true
            };
            // Contraseña inicial: el DNI. No pasa por la política de contraseñas
            // porque el usuario está obligado a cambiarla la primera vez que entra.
            user.PasswordHash = userManager.PasswordHasher.HashPassword(user, user.UserName);

            return await InTransactionAsync(async () =>
            {
                var created = await userManager.CreateAsync(user);
                if (!created.Succeeded) return Fail(created);

                var roles = await SetRolesAsync(user, model.FunctionalRole, model.IsAdmin);
                if (!roles.Succeeded) return Fail(roles);

                await SyncPersonAsync(user, model);
                if (afterCreate is not null)
                    await afterCreate(user.Id);
                logger.LogInformation("Usuario {UserName} creado.", user.UserName);
                return AccountResult.Ok();
            });
        }

        public async Task<AccountResult> UpdateUserAsync(UserFormDto model, string currentUserId)
        {
            if (model.Id is null) return AccountResult.Fail("Falta el usuario a modificar.");
            if (Validate(model) is { } invalid) return invalid;
            if (ValidateRole(model) is { } invalidRole) return invalidRole;
            if (await ValidateStudentAsync(model) is { } invalidStudent) return invalidStudent;
            if (await ValidateEducationalEmailAsync(model) is { } invalidEmail) return invalidEmail;
            if (string.IsNullOrWhiteSpace(model.FunctionalRole) && !model.IsAdmin)
                return AccountResult.Fail("Elegí un rol o marcá al usuario como administrador.");

            var user = await userManager.FindByIdAsync(model.Id);
            if (user is null) return AccountResult.Fail("El usuario ya no existe.");
            if (await userManager.IsInRoleAsync(user, AppRoles.Preceptor)
                && model.FunctionalRole != AppRoles.Preceptor
                && await context.DivisionPreceptorAssignments.AnyAsync(a => a.PreceptorId == user.Id && a.EndDate == null))
                return AccountResult.Fail("Antes de quitarle el rol de preceptor, reasigná sus divisiones y finalizá sus suplencias.");

            var wasAdmin = await userManager.IsInRoleAsync(user, AppRoles.Administrador);
            if (wasAdmin && !model.IsAdmin)
            {
                if (user.Id == currentUserId)
                    return AccountResult.Fail("No podés quitarte el rol de administrador a vos mismo.");
                if (await CountAdminsAsync() <= 1)
                    return AccountResult.Fail("Tiene que quedar al menos un administrador.");
            }

            return await InTransactionAsync(async () =>
            {
                var newUserName = model.UserName;
                if (!string.Equals(user.UserName, newUserName, StringComparison.Ordinal))
                {
                    var renamed = await userManager.SetUserNameAsync(user, newUserName);
                    if (!renamed.Succeeded) return Fail(renamed);
                }

                var newEmail = NullIfEmpty(model.Email);
                if (!string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
                {
                    var email = await userManager.SetEmailAsync(user, newEmail);
                    if (!email.Succeeded) return Fail(email);
                }

                user.Name = model.Name.Trim();
                user.Surname = model.Surname.Trim();
                var updated = await userManager.UpdateAsync(user);
                if (!updated.Succeeded) return Fail(updated);

                var roles = await SetRolesAsync(user, model.FunctionalRole, model.IsAdmin);
                if (!roles.Succeeded) return Fail(roles);

                await SyncPersonAsync(user, model);

                // Invalida las sesiones abiertas para que tomen los roles y datos nuevos.
                await userManager.UpdateSecurityStampAsync(user);
                return AccountResult.Ok();
            });
        }

        public async Task<AccountResult> UpdateResponsibleAsync(UserFormDto model, Func<Task>? afterUpdate = null)
        {
            if (model.Id is null) return AccountResult.Fail("Falta el responsable a modificar.");
            var user = await userManager.FindByIdAsync(model.Id);
            if (user is null) return AccountResult.Fail("El responsable ya no existe.");
            if (!await userManager.IsInRoleAsync(user, AppRoles.Responsable))
                return AccountResult.Fail("La cuenta ya no tiene el rol de responsable.");

            // El DNI (usuario) y el rol no se cambian desde acá: solo el administrador
            model.UserName = user.UserName ?? string.Empty;
            model.FunctionalRole = AppRoles.Responsable;
            model.IsAdmin = await userManager.IsInRoleAsync(user, AppRoles.Administrador);
            if (Validate(model) is { } invalid) return invalid;
            if (ValidateRole(model) is { } invalidRole) return invalidRole;
            if (await ValidateStudentAsync(model) is { } invalidStudent) return invalidStudent;
            model.EducationalEmail = null;

            return await InTransactionAsync(async () =>
            {
                var newEmail = NullIfEmpty(model.Email);
                if (!string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
                {
                    var email = await userManager.SetEmailAsync(user, newEmail);
                    if (!email.Succeeded) return Fail(email);
                }

                user.Name = model.Name.Trim();
                user.Surname = model.Surname.Trim();
                var updated = await userManager.UpdateAsync(user);
                if (!updated.Succeeded) return Fail(updated);

                await SyncPersonAsync(user, model);
                if (afterUpdate is not null)
                    await afterUpdate();
                return AccountResult.Ok();
            });
        }

        public async Task<AccountResult> ResetPasswordAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user is null) return AccountResult.Fail("El usuario ya no existe.");
            if (await userManager.IsInRoleAsync(user, AppRoles.Preceptor)
                && await context.DivisionPreceptorAssignments.AnyAsync(a => a.PreceptorId == user.Id && a.EndDate == null))
                return AccountResult.Fail("No se puede eliminar el preceptor mientras tenga divisiones o suplencias activas.");

            // La contraseña vuelve a ser el DNI y hay que cambiarla al entrar
            user.PasswordHash = userManager.PasswordHasher.HashPassword(user, user.UserName!);
            user.MustChangePassword = true;
            var updated = await userManager.UpdateAsync(user);
            if (!updated.Succeeded) return Fail(updated);

            // Cierra las sesiones abiertas con la contraseña anterior
            await userManager.UpdateSecurityStampAsync(user);

            // Quita el bloqueo temporal por intentos fallidos, pero no el que puso un administrador
            await userManager.ResetAccessFailedCountAsync(user);
            if (user.LockoutEnd is { } end && end.Year < 9999)
            {
                await userManager.SetLockoutEndDateAsync(user, null);
            }
            logger.LogInformation("Contraseña del usuario {UserName} restablecida.", user.UserName);
            return AccountResult.Ok();
        }

        public async Task<AccountResult> SetLockedAsync(string userId, bool locked, string currentUserId)
        {
            if (locked && userId == currentUserId)
                return AccountResult.Fail("No podés bloquear tu propia cuenta.");

            var user = await userManager.FindByIdAsync(userId);
            if (user is null) return AccountResult.Fail("El usuario ya no existe.");

            if (locked && await userManager.IsInRoleAsync(user, AppRoles.Administrador) && await CountAdminsAsync() <= 1)
                return AccountResult.Fail("No se puede bloquear al único administrador.");

            var enabled = await userManager.SetLockoutEnabledAsync(user, true);
            if (!enabled.Succeeded) return Fail(enabled);

            var lockout = await userManager.SetLockoutEndDateAsync(user, locked ? DateTimeOffset.MaxValue : null);
            if (!lockout.Succeeded) return Fail(lockout);

            if (!locked) await userManager.ResetAccessFailedCountAsync(user);
            await userManager.UpdateSecurityStampAsync(user);
            return AccountResult.Ok();
        }

        public async Task<AccountResult> DeleteUserAsync(string userId, string currentUserId)
        {
            if (userId == currentUserId)
                return AccountResult.Fail("No podés eliminar tu propia cuenta.");

            var user = await userManager.FindByIdAsync(userId);
            if (user is null) return AccountResult.Fail("El usuario ya no existe.");

            if (await userManager.IsInRoleAsync(user, AppRoles.Administrador) && await CountAdminsAsync() <= 1)
                return AccountResult.Fail("No se puede eliminar al único administrador.");

            // La Person asociada se conserva para no perder el historial (préstamos, solicitudes, etc.).
            var deleted = await userManager.DeleteAsync(user);
            return deleted.Succeeded ? AccountResult.Ok() : Fail(deleted);
        }

        public async Task<AccountResult> CreateInitialAdminAsync(InitialAdminDto model)
        {
            if (Validate(model) is { } invalid) return invalid;
            if (ValidateRole(model) is { } invalidRole) return invalidRole;
            if (await ValidateStudentAsync(model) is { } invalidStudent) return invalidStudent;
            if (await ValidateEducationalEmailAsync(model) is { } invalidEmail) return invalidEmail;

            await SetupLock.WaitAsync();
            try
            {
                if (await AnyUserExistsAsync())
                    return AccountResult.Fail("El sistema ya tiene usuarios. Iniciá sesión.");

                var user = new ApplicationUser
                {
                    UserName = model.UserName,
                    Name = model.Name.Trim(),
                    Surname = model.Surname.Trim(),
                    Email = NullIfEmpty(model.Email),
                    MustChangePassword = false
                };

                return await InTransactionAsync(async () =>
                {
                    var created = await userManager.CreateAsync(user, model.Password);
                    if (!created.Succeeded) return Fail(created);

                    var roles = await SetRolesAsync(user, model.FunctionalRole, isAdmin: true);
                    if (!roles.Succeeded) return Fail(roles);

                    await SyncPersonAsync(user, model);
                    logger.LogInformation("Administrador inicial {UserName} creado.", user.UserName);
                    return AccountResult.Ok();
                });
            }
            finally
            {
                SetupLock.Release();
            }
        }

        // ---------- Auxiliares ----------

        /// <summary>Valida las anotaciones del modelo (DNI, nombre, correo...) también fuera de los formularios.</summary>
        private static AccountResult? Validate(object model)
        {
            var results = new List<ValidationResult>();
            return Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true)
                ? null
                : AccountResult.Fail(string.Join(" ", results.Select(r => r.ErrorMessage)));
        }

        private static AccountResult? ValidateRole(UserFormDto model)
        {
            if (!IsValidFunctionalRole(model.FunctionalRole))
                return AccountResult.Fail("El rol elegido no existe.");
            // La responsabilidad de computadoras es propia del EMATP; para otros roles se descarta
            if (model.FunctionalRole != AppRoles.Ematp)
                model.ManagesComputers = false;
            // Los responsables no son personal ni estudiantes: no llevan fecha de nacimiento
            if (model.FunctionalRole == AppRoles.Responsable)
                model.BirthDate = null;
            return null;
        }

        /// <summary>
        /// Datos propios del estudiante: el año es obligatorio y el turno se obtiene de su división.
        /// La orientación es obligatoria desde el año configurado y queda vacía antes (ciclo básico).
        /// </summary>
        private async Task<AccountResult?> ValidateStudentAsync(UserFormDto model)
        {
            if (model.FunctionalRole != AppRoles.Estudiante)
            {
                model.SchoolYearId = null;
                model.DivisionId = null;
                // El EMATP puede tener la orientación de su depósito (opcional); el resto de los roles, no
                if (model.FunctionalRole != AppRoles.Ematp || model.OrientationId is null)
                {
                    model.OrientationId = null;
                    return null;
                }
                return await ValidateOrientationAsync(model.OrientationId.Value, model.Id);
            }

            var school = await schoolSettings.GetAsync();
            var startYear = school.OrientationStartYear;

            if (model.SchoolYearId is not { } schoolYearId)
                return AccountResult.Fail("Elegí el año del estudiante.");
            var selectedYear = await context.SchoolYears.AsNoTracking()
                .SingleOrDefaultAsync(y => y.Id == schoolYearId);
            if (selectedYear is null)
                return AccountResult.Fail("El año elegido ya no existe.");
            if (model.DivisionId is { } divisionId)
            {
                var division = await context.Divisions.AsNoTracking()
                    .Where(d => d.Id == divisionId && d.SchoolYearId == schoolYearId)
                    .Select(d => new { d.AreaId, d.Shift })
                    .SingleOrDefaultAsync();
                if (division is null)
                    return AccountResult.Fail("La división elegida no pertenece al año seleccionado.");
                if (division.AreaId is null || division.Shift is null)
                {
                    var isAlreadyAssigned = model.Id is not null
                        && await context.People.OfType<Student>()
                            .AnyAsync(s => s.PersonId == model.Id && s.DivisionId == divisionId);
                    if (!isAlreadyAssigned)
                        return AccountResult.Fail("La división todavía no tiene salón y turno configurados por Dirección.");
                }
            }

            if (selectedYear.Number < startYear)
            {
                model.OrientationId = null;
                return null;
            }

            if (model.OrientationId is null)
                return AccountResult.Fail($"Desde {startYear}.º año hay que elegir la orientación.");

            return await ValidateOrientationAsync(model.OrientationId.Value, model.Id);
        }

        /// <summary>
        /// Correo educativo: no lo tienen los responsables (ni los usuarios sin rol en la escuela) y no
        /// puede tenerlo otra persona.
        /// </summary>
        private async Task<AccountResult?> ValidateEducationalEmailAsync(UserFormDto model)
        {
            if (!AppRoles.PuedeTenerCorreoEducativo(model.FunctionalRole))
                model.EducationalEmail = null;
            if (model.EducationalEmail is not { } email)
                return null;
            var taken = await context.People.AnyAsync(p => p.EducationalEmail == email && p.PersonId != model.Id);
            return taken ? AccountResult.Fail("Ese correo educativo ya lo tiene otra persona.") : null;
        }

        /// <summary>
        /// La orientación tiene que existir. Una desactivada solo se acepta si el usuario ya la tenía
        /// (como estudiante o como EMATP).
        /// </summary>
        private async Task<AccountResult?> ValidateOrientationAsync(int orientationId, string? userId)
        {
            var orientation = await context.Orientations.AsNoTracking().SingleOrDefaultAsync(o => o.Id == orientationId);
            if (orientation is null)
                return AccountResult.Fail("La orientación elegida no existe.");

            if (!orientation.IsActive)
            {
                var hadIt = userId is not null && (
                    await context.People.OfType<Student>().AnyAsync(s => s.PersonId == userId && s.OrientationId == orientationId)
                    || await context.People.OfType<EMATP>().AnyAsync(e => e.PersonId == userId && e.OrientationId == orientationId));
                if (!hadIt)
                    return AccountResult.Fail("La orientación elegida está desactivada.");
            }
            return null;
        }

        private static bool IsValidFunctionalRole(string? role) =>
            string.IsNullOrWhiteSpace(role) || AppRoles.Funcionales.Contains(role);

        private static string? NullIfEmpty(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static AccountResult Fail(IdentityResult result) =>
            AccountResult.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));

        private async Task<int> CountAdminsAsync() =>
            (await userManager.GetUsersInRoleAsync(AppRoles.Administrador)).Count;

        private async Task<IdentityResult> SetRolesAsync(ApplicationUser user, string? functionalRole, bool isAdmin)
        {
            var desired = new HashSet<string>();
            if (isAdmin) desired.Add(AppRoles.Administrador);
            if (!string.IsNullOrWhiteSpace(functionalRole)) desired.Add(functionalRole);

            var current = await userManager.GetRolesAsync(user);
            var toRemove = current.Where(r => !desired.Contains(r)).ToList();
            var toAdd = desired.Where(r => !current.Contains(r)).ToList();

            if (toRemove.Count > 0)
            {
                var removed = await userManager.RemoveFromRolesAsync(user, toRemove);
                if (!removed.Succeeded) return removed;
            }
            if (toAdd.Count > 0)
            {
                var added = await userManager.AddToRolesAsync(user, toAdd);
                if (!added.Succeeded) return added;
            }
            return IdentityResult.Success;
        }

        /// <summary>
        /// Crea o actualiza la Person del usuario según su rol funcional. Si el usuario deja de tener
        /// rol funcional, su Person se conserva tal cual para mantener el historial.
        /// </summary>
        private async Task SyncPersonAsync(ApplicationUser user, UserFormDto model)
        {
            var type = AppRoles.ToTypePerson(model.FunctionalRole);
            if (type is null) return;

            var current = await context.People.AsNoTracking()
                .Where(p => p.PersonId == user.Id)
                .Select(p => (TypePerson?)p.TypePerson)
                .SingleOrDefaultAsync();

            if (current == TypePerson.Student && type != TypePerson.Student)
            {
                await context.People.OfType<Student>()
                    .Where(s => s.PersonId == user.Id)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(p => p.SchoolYearId, (int?)null)
                        .SetProperty(p => p.DivisionId, (int?)null)
                        .SetProperty(p => p.OrientationId, (int?)null));
            }

            if (current is null)
            {
                context.People.Add(CreatePerson(type.Value, user, model));
                await context.SaveChangesAsync();
                return;
            }

            if (current != type)
            {
                // El tipo de persona es el discriminador de la jerarquía Person: EF no permite
                // cambiarlo con el modelo, así que se actualiza la columna directamente.
                var entity = context.Model.FindEntityType(typeof(Person))!;
                var table = entity.GetTableName();
                var discriminator = entity.FindProperty(nameof(Person.TypePerson))!.GetColumnName();
                var key = entity.FindProperty(nameof(Person.PersonId))!.GetColumnName();
                var sql = "UPDATE `" + table + "` SET `" + discriminator + "` = {0} WHERE `" + key + "` = {1}";
                await context.Database.ExecuteSqlRawAsync(sql, (int)type.Value, user.Id);
            }

            await context.People
                .Where(p => p.PersonId == user.Id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.Name, user.Name)
                    .SetProperty(p => p.Surname, user.Surname)
                    .SetProperty(p => p.Email, user.Email)
                    .SetProperty(p => p.CellPhoneNumber, model.CellPhoneNumber)
                    .SetProperty(p => p.BirthDate, model.BirthDate)
                    .SetProperty(p => p.EducationalEmail, model.EducationalEmail));

            if (type == TypePerson.Student)
            {
                await context.People.OfType<Student>()
                    .Where(s => s.PersonId == user.Id)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(p => p.SchoolYearId, model.SchoolYearId)
                        .SetProperty(p => p.DivisionId, model.DivisionId)
                        .SetProperty(p => p.OrientationId, model.OrientationId));
            }

            if (type == TypePerson.EMATP)
            {
                await context.People.OfType<EMATP>()
                    .Where(e => e.PersonId == user.Id)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(e => e.ManagesComputers, model.ManagesComputers)
                        .SetProperty(e => e.OrientationId, model.OrientationId));
            }
        }

        private static Person CreatePerson(TypePerson type, ApplicationUser user, UserFormDto model)
        {
            Person person = type switch
            {
                TypePerson.SchoolDirector => new SchoolPrincipal(),
                TypePerson.EMATP => new EMATP { ManagesComputers = model.ManagesComputers, OrientationId = model.OrientationId },
                TypePerson.Teacher => new Professor(),
                TypePerson.Preceptor => new Preceptor(),
                TypePerson.Secretary => new Secretary(),
                TypePerson.Student => new Student
                {
                    SchoolYearId = model.SchoolYearId,
                    DivisionId = model.DivisionId,
                    OrientationId = model.OrientationId
                },
                TypePerson.Responsible => new Responsible(),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Tipo de persona sin rol funcional.")
            };
            person.PersonId = user.Id;
            person.Name = user.Name;
            person.Surname = user.Surname;
            person.Email = user.Email;
            person.CellPhoneNumber = model.CellPhoneNumber;
            person.BirthDate = model.BirthDate;
            person.EducationalEmail = model.EducationalEmail;
            person.Gender = TypeGender.Other;
            return person;
        }

        private async Task<AccountResult> InTransactionAsync(Func<Task<AccountResult>> action)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var result = await action();
                if (result.Succeeded)
                {
                    await transaction.CommitAsync();
                }
                else
                {
                    await transaction.RollbackAsync();
                    context.ChangeTracker.Clear();
                }
                return result;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                context.ChangeTracker.Clear();
                logger.LogError(ex, "Error al guardar los cambios de una cuenta.");
                return AccountResult.Fail("No se pudieron guardar los cambios. Revisá los datos e intentá de nuevo.");
            }
        }

    }
}
