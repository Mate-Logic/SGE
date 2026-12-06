using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.Personal;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de las personas (<see cref="Person"/>).
    /// Lo usa EducationalEmailService con ProjectToType. Name, Surname, Email, CellPhoneNumber,
    /// TypePerson y EducationalEmail coinciden por nombre; los datos de curso solo existen en
    /// <see cref="Student"/>. El DTO coincide por nombre con su view model.
    /// </summary>
    public class PersonMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Profesores para elegir (por ejemplo, en un préstamo sin reserva)
            config.NewConfig<Professor, PersonOptionDto>()
                .Map(dest => dest.Id, src => src.PersonId)
                .Map(dest => dest.Name, src => src.Surname + ", " + src.Name);

            config.NewConfig<Person, EducationalEmailStatusDto>()
                .Map(dest => dest.Shift, src => src is Student && ((Student)src).Division != null
                    ? ((Student)src).Division!.Shift : null)
                .Map(dest => dest.SchoolYear, src => src is Student && ((Student)src).SchoolYear != null
                    ? (int?)((Student)src).SchoolYear!.Number : null)
                .Map(dest => dest.Division, src => src is Student && ((Student)src).Division != null
                    ? ((Student)src).Division!.Name : null)
                .Map(dest => dest.OrientationName, src => src is Student && ((Student)src).Orientation != null
                    ? ((Student)src).Orientation!.Name : null)
                // El DNI (usuario de la cuenta) y la solicitud abierta los completa el servicio
                .Ignore(dest => dest.Dni!)
                .Ignore(dest => dest.OpenRequestStatus!)
                .Ignore(dest => dest.OpenRequestDate!)
                .Ignore(dest => dest.EstimatedCompletionDate!);
        }
    }
}
