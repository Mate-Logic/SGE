using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.Personal;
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
                // El correo educativo no tiene descripción: se titula con el nombre de quien lo pidió
                .Map(dest => dest.ShortDescription, src => src is EducationalEmailRequest
                    ? "Correo educativo: " + ((EducationalEmailRequest)src).Requester.Surname + ", " + ((EducationalEmailRequest)src).Requester.Name
                    : src.ShortDescription)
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
                // Correo educativo: datos actuales de quien lo pidió (el DNI lo agrega RequestService).
                // Los datos de curso solo existen si es estudiante.
                .Map(dest => dest.RequesterId, src => src is EducationalEmailRequest ? ((EducationalEmailRequest)src).RequesterId : null)
                .Map(dest => dest.RequesterName, src => src is EducationalEmailRequest ? ((EducationalEmailRequest)src).Requester.Name : null)
                .Map(dest => dest.RequesterSurname, src => src is EducationalEmailRequest ? ((EducationalEmailRequest)src).Requester.Surname : null)
                .Map(dest => dest.RequesterEmail, src => src is EducationalEmailRequest ? ((EducationalEmailRequest)src).Requester.Email : null)
                .Map(dest => dest.RequesterCellPhoneNumber, src => src is EducationalEmailRequest ? ((EducationalEmailRequest)src).Requester.CellPhoneNumber : null)
                .Map(dest => dest.RequesterEducationalEmail, src => src is EducationalEmailRequest ? ((EducationalEmailRequest)src).Requester.EducationalEmail : null)
                .Map(dest => dest.RequesterType, src => src is EducationalEmailRequest ? (TypePerson?)((EducationalEmailRequest)src).Requester.TypePerson : null)
                .Map(dest => dest.RequesterShift, src => src is EducationalEmailRequest
                    && ((EducationalEmailRequest)src).Requester is Student
                    && ((Student)((EducationalEmailRequest)src).Requester).Division != null
                    ? ((Student)((EducationalEmailRequest)src).Requester).Division!.Shift : null)
                .Map(dest => dest.RequesterSchoolYear, src => src is EducationalEmailRequest
                    && ((EducationalEmailRequest)src).Requester is Student
                    && ((Student)((EducationalEmailRequest)src).Requester).SchoolYear != null
                    ? (int?)((Student)((EducationalEmailRequest)src).Requester).SchoolYear!.Number : null)
                .Map(dest => dest.RequesterDivision, src => src is EducationalEmailRequest
                    && ((EducationalEmailRequest)src).Requester is Student
                    && ((Student)((EducationalEmailRequest)src).Requester).Division != null
                    ? ((Student)((EducationalEmailRequest)src).Requester).Division!.Name : null)
                .Map(dest => dest.RequesterOrientationName, src => src is EducationalEmailRequest && ((EducationalEmailRequest)src).Requester is Student && ((Student)((EducationalEmailRequest)src).Requester).Orientation != null
                    ? ((Student)((EducationalEmailRequest)src).Requester).Orientation!.Name : null)
                .Ignore(dest => dest.RequesterDni!);

            // Formularios (view model → DTO → entidad) coinciden por nombre. La computadora, el profesor
            // y la fecha los pone RequestService. La solicitud de correo educativo la crea
            // EducationalEmailService con la persona conectada.
        }
    }
}
