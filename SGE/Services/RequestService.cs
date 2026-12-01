using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Request;
using Microsoft.AspNetCore.Components.Authorization;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.Personal;
using Microsoft.EntityFrameworkCore;
using Mapster;
using MapsterMapper;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using System.Security.Claims;
using SGE.Data;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;

namespace SGE.Services
{
    public interface IRequestService
    {
        /// <summary>Reporta una solicitud sobre una computadora a nombre del usuario conectado.</summary>
        Task<bool> SaveComputerRequest(int computerId, ComputerRequestDto request);
        Task<bool> SaveStudentAccountRequest(StudentAccountRequestDto request);
        Task<bool> UpdateStatus(int Id, RequestStatus status);
        Task<bool> UpdateDate(int Id, DateTime estimated);
        Task<RequestDetailsDto> GetRequestDetails(int Id);
        Task DelRequest(int Id);
        Task<List<RequestDto>> GetListRequests(bool? forManagement = false);
    }

    public class RequestService : IRequestService
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;
        public RequestService(SGEDbContext context, AuthenticationStateProvider authenticationStateProvider, IMapper mapper)
        {
            _context = context;
            _authenticationStateProvider = authenticationStateProvider;
            _mapper = mapper;
        }
        public async Task<bool> SaveComputerRequest(int computerId, ComputerRequestDto request)
        {
            // Los datos del formulario coinciden por nombre (Data/Mapping/RequestMapping)
            RequestComputer save;
            if (request.Type == TypeRequest.FailureReport)
            {
                FailureRequest failure = _mapper.Map<FailureRequest>(request);
                failure.FailureDescription = request.FailureDescription ?? "No se específico la falla";
                save = failure;
            }
            else if (request.Type == TypeRequest.ProgramInstallation)
            {
                InstallationRequest installation = _mapper.Map<InstallationRequest>(request);
                installation.NameProgram = request.NameProgram ?? "No se específico el nombre del programa.";
                save = installation;
            }
            else
            {
                return false;
            }

            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            save.ComputerId = computerId;
            save.ProfessorId = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            save.RequestDate = DateTime.Now;
            return await SaveRequest(save);
        }
        public async Task<bool> SaveStudentAccountRequest(StudentAccountRequestDto request)
        {
            StudentAccountRequest save = _mapper.Map<StudentAccountRequest>(request);
            // En la entidad es un campo (no una propiedad): se asigna aparte
            save.StudentCellPhoneNumber = request.StudentCellPhoneNumber;
            save.RequestDate = DateTime.Now;
            return await SaveRequest(save);
        }
        private async Task<bool> SaveRequest(RequestEMATP request)
        {
            if (request != null)
            {
                try
                {
                    // EF Core relaciona el profesor y el ordenador por sus claves foráneas
                    // (ProfessorId y ComputerId), no hace falta cargar las entidades
                    _context.ComputerRequests.Add(request);

                    if (request is RequestComputer requestComputer)
                        await UpdateComputerStatus(requestComputer.ComputerId);

                    await _context.SaveChangesAsync();

                    return true;
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }
        public async Task<RequestDetailsDto> GetRequestDetails(int Id)
        {
            // El mapeo (Data/Mapping/RequestMapping) se traduce a la consulta: solo los datos del tipo
            // de solicitud, y de la computadora solo el nombre
            return await _context.ComputerRequests.AsNoTracking()
                .Where(r => r.Id == Id)
                .ProjectToType<RequestDetailsDto>(_mapper.Config)
                .SingleOrDefaultAsync()
                ?? throw new InvalidOperationException("No se encontró el reporte.");
        }

        public async Task DelRequest(int Id)
        {
            try
            {
                RequestEMATP? request = await _context.ComputerRequests.FindAsync(Id);
                if (request != null)
                {
                    request.Status = RequestStatus.Archivada;
                    await _context.SaveChangesAsync();
                }
            }
            catch
            {
                throw new InvalidOperationException("No se pudo eliminar la solicitud.");
            }
        }
        public async Task<bool> UpdateStatus(int Id, RequestStatus status)
        {
            try
            {
                RequestEMATP? request = await _context.ComputerRequests.FindAsync(Id);
                if (request == null)
                    return false;

                request.Status = status;

                if (request is RequestComputer computerRequest)
                    await UpdateComputerStatus(computerRequest.ComputerId);

                if (status == RequestStatus.Completada)
                    request.EstimatedCompletionDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> UpdateDate(int Id, DateTime estimated)
        {
            try
            {
                RequestEMATP? request = await _context.ComputerRequests.FindAsync(Id);
                if (request == null)
                    return false;

                request.RequestStartDate = DateTime.Now;
                request.EstimatedCompletionDate = estimated;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<List<RequestDto>> GetListRequests(bool? forManagement = false)
        {
            // Autenticación 
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            var personIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            IQueryable<RequestEMATP> requests = _context.ComputerRequests.AsNoTracking()
                .Where(e => e.Status != RequestStatus.Archivada);

            // Fuera de la gestión, cada uno ve solo las suyas (el filtro va en la consulta, no en memoria)
            if (forManagement == false)
                // RequestComputer no está mapeada en EF: se pregunta por cada tipo concreto
                requests = requests.Where(r =>
                    (r is FailureRequest && ((FailureRequest)r).ProfessorId == personIdClaim)
                    || (r is InstallationRequest && ((InstallationRequest)r).ProfessorId == personIdClaim));

            // El mapeo (Data/Mapping/RequestMapping) se traduce a la consulta
            return await requests
                .ProjectToType<RequestDto>(_mapper.Config)
                .ToListAsync();
        }
        private async Task UpdateComputerStatus(int computerId)
        {
            // Solo las solicitudes de esta computadora (antes se traían todas las solicitudes de la base).
            // Se cargan en el contexto y se leen de Local para contar también los cambios sin guardar:
            // la solicitud nueva (SaveRequest) o el estado recién cambiado (UpdateStatus).
            // RequestComputer no está mapeada en EF: se carga cada tipo concreto
            await _context.ComputerRequests.OfType<FailureRequest>()
                .Where(r => r.ComputerId == computerId)
                .LoadAsync();
            await _context.ComputerRequests.OfType<InstallationRequest>()
                .Where(r => r.ComputerId == computerId)
                .LoadAsync();
            List<RequestStatus> statuses = _context.ComputerRequests.Local
                .OfType<RequestComputer>()
                .Where(r => r.ComputerId == computerId)
                .Select(r => r.Status)
                .ToList();

            var computer = await _context.Computers.FindAsync(computerId);
            if (computer == null)
                return;

            // Con alguna pendiente (o sin solicitudes): fallas; con alguna en proceso: mantenimiento
            if (statuses.Count == 0 || statuses.Contains(RequestStatus.Pendiente))
                computer.Status = ComputerStatus.Fallas;
            else if (statuses.Contains(RequestStatus.EnProceso))
                computer.Status = ComputerStatus.Mantenimiento;
            else
                computer.Status = ComputerStatus.Operativo;
        }

    }
}
