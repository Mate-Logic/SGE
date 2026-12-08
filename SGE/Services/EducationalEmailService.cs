using System.Security.Claims;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.Personal;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Request;

namespace SGE.Services
{
    public interface IEducationalEmailService
    {
        /// <summary>
        /// Datos de la persona conectada y el estado de su correo educativo.
        /// Null si no tiene un rol que pueda tener correo educativo (por ejemplo, los responsables).
        /// </summary>
        Task<EducationalEmailStatusDto?> GetMyStatusAsync();
        /// <summary>Pide el correo educativo para la persona conectada.</summary>
        Task<OperationResult> RequestAsync();
    }

    /// <summary>
    /// Solicitud del correo educativo del lado de quien lo pide: cualquier rol de la escuela salvo los
    /// responsables. La gestión (completarla y cargar el correo creado) la hace el EMATP desde las
    /// peticiones (RequestService).
    /// </summary>
    public class EducationalEmailService(
        SGEDbContext context,
        IMapper mapper,
        AuthenticationStateProvider authenticationStateProvider,
        ISchoolSettingsService settings) : IEducationalEmailService
    {
        public async Task<EducationalEmailStatusDto?> GetMyStatusAsync()
        {
            var personId = await GetUserIdAsync();
            if (personId is null)
                return null;

            // El mapeo (Data/Mapping/PersonMapping) se traduce a la consulta
            var status = await CanHaveEducationalEmail(personId)
                .ProjectToType<EducationalEmailStatusDto>(mapper.Config)
                .SingleOrDefaultAsync();
            if (status is null)
                return null;

            // DNI: es el usuario de la cuenta
            status.Dni = await context.Users.AsNoTracking()
                .Where(u => u.Id == personId)
                .Select(u => u.UserName)
                .SingleOrDefaultAsync();

            var open = await OpenRequests(personId)
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new { r.Status, r.RequestDate, r.EstimatedCompletionDate })
                .FirstOrDefaultAsync();
            if (open is not null)
            {
                status.OpenRequestStatus = open.Status;
                status.OpenRequestDate = open.RequestDate;
                status.EstimatedCompletionDate = open.EstimatedCompletionDate;
            }
            return status;
        }

        public async Task<OperationResult> RequestAsync()
        {
            if (!(await settings.GetAsync()).EducationalEmailRequestsEnabled)
                return OperationResult.Fail("La solicitud de correo educativo no está disponible.");

            var personId = await GetUserIdAsync();
            var person = personId is null ? null : await CanHaveEducationalEmail(personId)
                .Select(p => new { p.EducationalEmail })
                .SingleOrDefaultAsync();
            if (person is null)
                return OperationResult.Fail("Tu rol no puede pedir correo educativo.");
            if (person.EducationalEmail is not null)
                return OperationResult.Fail("Ya tenés un correo educativo asignado.");
            if (await OpenRequests(personId!).AnyAsync())
                return OperationResult.Fail("Ya tenés una solicitud en curso.");

            context.ComputerRequests.Add(new EducationalEmailRequest
            {
                RequesterId = personId!,
                RequestDate = DateTime.Now,
                Status = RequestStatus.Pendiente
            });
            await context.SaveChangesAsync();
            return OperationResult.Ok();
        }

        /// <summary>La persona, si su rol puede tener correo educativo (todos salvo los responsables).</summary>
        private IQueryable<Person> CanHaveEducationalEmail(string personId) =>
            context.People.AsNoTracking()
                .Where(p => p.PersonId == personId && p.TypePerson != TypePerson.Responsible);

        /// <summary>Solicitudes de correo de la persona que todavía no se completaron.</summary>
        private IQueryable<EducationalEmailRequest> OpenRequests(string personId) =>
            context.ComputerRequests.OfType<EducationalEmailRequest>().AsNoTracking()
                .Where(r => r.RequesterId == personId
                    && (r.Status == RequestStatus.Pendiente || r.Status == RequestStatus.EnProceso));

        private async Task<string?> GetUserIdAsync()
        {
            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            return authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
