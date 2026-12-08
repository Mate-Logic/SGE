using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.People;
using SGE.Data.Models.Personal;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos del buscador de estudiantes y de sus responsables. El DNI es el usuario de la cuenta,
    /// que no es una navegación de Person: lo completa StudentService con una sola consulta.
    /// </summary>
    public class StudentMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Student, StudentSearchItemDto>()
                .Map(dest => dest.Id, src => src.PersonId)
                .Map(dest => dest.SchoolYearNumber, src => src.SchoolYear != null ? (int?)src.SchoolYear.Number : null)
                .Map(dest => dest.DivisionName, src => src.Division != null ? src.Division.Name : null)
                .Map(dest => dest.Shift, src => src.Division != null ? src.Division.Shift : null)
                .Ignore(dest => dest.Dni!);

            config.NewConfig<StudentResponsible, StudentResponsibleDto>()
                .Map(dest => dest.Id, src => src.ResponsibleId)
                .Map(dest => dest.Name, src => src.Responsible.Name)
                .Map(dest => dest.Surname, src => src.Responsible.Surname)
                .Map(dest => dest.CellPhoneNumber, src => src.Responsible.CellPhoneNumber)
                .Map(dest => dest.Email, src => src.Responsible.Email)
                .Ignore(dest => dest.Dni!);

            config.NewConfig<Student, StudentDetailsDto>()
                .Map(dest => dest.Id, src => src.PersonId)
                .Map(dest => dest.SchoolYearNumber, src => src.SchoolYear != null ? (int?)src.SchoolYear.Number : null)
                .Map(dest => dest.DivisionName, src => src.Division != null ? src.Division.Name : null)
                .Map(dest => dest.Shift, src => src.Division != null ? src.Division.Shift : null)
                .Map(dest => dest.AreaName, src => src.Division != null && src.Division.Area != null ? src.Division.Area.Name : null)
                .Map(dest => dest.OrientationName, src => src.Orientation != null ? src.Orientation.Name : null)
                .Map(dest => dest.TitularPreceptorName, src => src.Division != null
                    ? src.Division.PreceptorAssignments
                        .Where(a => a.Role == DivisionPreceptorRole.Titular && a.EndDate == null)
                        .OrderByDescending(a => a.StartDate)
                        .Select(a => a.Preceptor.Surname + ", " + a.Preceptor.Name)
                        .FirstOrDefault()
                    : null)
                .Map(dest => dest.SubstitutePreceptorName, src => src.Division != null
                    ? src.Division.PreceptorAssignments
                        .Where(a => a.Role == DivisionPreceptorRole.Suplente && a.EndDate == null)
                        .OrderByDescending(a => a.StartDate)
                        .Select(a => a.Preceptor.Surname + ", " + a.Preceptor.Name)
                        .FirstOrDefault()
                    : null)
                // Primero los tutores legales, después familiares y autorizados a retirar
                .Map(dest => dest.Responsibles, src => src.ResponsibleLinks
                    .OrderBy(l => l.Level)
                    .ThenBy(l => l.Responsible.Surname)
                    .ThenBy(l => l.Responsible.Name))
                .Ignore(dest => dest.Dni!)
                .Ignore(dest => dest.CanManageResponsibles);

            // Al agregar un responsable por DNI: sus datos, si ya tiene cuenta (el estado lo pone el servicio)
            config.NewConfig<Responsible, ResponsibleLookupDto>()
                .Ignore(dest => dest.Status);

            // Responsable nuevo: su cuenta se crea como cualquier usuario (el DNI es el usuario)
            config.NewConfig<ResponsibleFormDto, UserFormDto>()
                .Map(dest => dest.UserName, src => src.Dni);

            // Vínculo: nivel y parentesco; el estudiante y el responsable los pone el servicio
            config.NewConfig<ResponsibleFormDto, StudentResponsible>()
                .Ignore(dest => dest.StudentId)
                .Ignore(dest => dest.ResponsibleId)
                .Ignore(dest => dest.Student)
                .Ignore(dest => dest.Responsible);
        }
    }
}
