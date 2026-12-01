using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Request;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de las solicitudes (<see cref="RequestEMATP"/> y sus tipos).
    /// Entidad → DTO: lo usa RequestService con ProjectToType. Los datos de cada tipo se leen con
    /// «src is X ? ((X)src)... : null», que EF traduce con el discriminador (TPH).
    /// RequestComputer no está mapeada en EF (es solo una clase base en C#): en las consultas hay que
    /// preguntar por FailureRequest e InstallationRequest.
    /// DTO ↔ view model: lo usan las pantallas con IMapper.
    /// </summary>
    public class RequestMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Listados. Id, Type, ShortDescription, RequestDate y Status coinciden por nombre.
            config.NewConfig<RequestEMATP, RequestDto>()
                .Map(dest => dest.ProfessorId, src =>
                    src is FailureRequest ? ((FailureRequest)src).ProfessorId
                    : src is InstallationRequest ? ((InstallationRequest)src).ProfessorId
                    : null);

            config.NewConfig<RequestDto, RequestViewModel>()
                // Mapster compara nombres de forma exacta: «ID» del view model no coincide con «Id»
                .Map(dest => dest.ID, src => src.Id);

            // Detalle: solo los datos que muestra la pantalla según el tipo.
            // RequestDetailsDto → RequestDetailsViewModel coincide por nombre.
            config.NewConfig<RequestEMATP, RequestDetailsDto>()
                .Map(dest => dest.ComputerName, src =>
                    src is FailureRequest ? ((FailureRequest)src).Computer.DeviceName
                    : src is InstallationRequest ? ((InstallationRequest)src).Computer.DeviceName
                    : null)
                .Map(dest => dest.FailureDescription, src => src is FailureRequest ? ((FailureRequest)src).FailureDescription : null)
                .Map(dest => dest.Preority, src => src is FailureRequest ? (FailurePreority?)((FailureRequest)src).Preority : null)
                .Map(dest => dest.NameProgram, src => src is InstallationRequest ? ((InstallationRequest)src).NameProgram : null)
                .Map(dest => dest.VersionProgram, src => src is InstallationRequest ? ((InstallationRequest)src).VersionProgram : null)
                .Map(dest => dest.StudentName, src => src is StudentAccountRequest ? ((StudentAccountRequest)src).StudentName : null)
                .Map(dest => dest.StudentSurname, src => src is StudentAccountRequest ? ((StudentAccountRequest)src).StudentSurname : null)
                .Map(dest => dest.StudentEmail, src => src is StudentAccountRequest ? ((StudentAccountRequest)src).StudentEmail : null)
                .Map(dest => dest.SchoolYear, src => src is StudentAccountRequest ? ((StudentAccountRequest)src).SchoolYear : null)
                .Map(dest => dest.SchoolDivision, src => src is StudentAccountRequest ? ((StudentAccountRequest)src).SchoolDivision : null);

            // Formularios (view model → DTO → entidad) coinciden por nombre. La computadora, el profesor
            // y la fecha los pone RequestService.
        }
    }
}
