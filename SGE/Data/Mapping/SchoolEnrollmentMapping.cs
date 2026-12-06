using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models;
using SGE.Data.Models.People;
using SGE.Data.Models.SchoolArea;

namespace SGE.Data.Mapping
{
    public class SchoolEnrollmentMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<SchoolYear, SchoolYearOptionDto>();

            config.NewConfig<Area, DivisionAreaOptionDto>();

            config.NewConfig<Division, DivisionOptionDto>()
                .Map(dest => dest.SchoolYearNumber, src => src.SchoolYear.Number)
                .Map(dest => dest.AreaName, src => src.Area != null ? src.Area.Name : null);

            config.NewConfig<Division, DivisionManagementDto>()
                .Map(dest => dest.SchoolYearNumber, src => src.SchoolYear.Number)
                .Map(dest => dest.AreaName, src => src.Area != null ? src.Area.Name : null)
                .Map(dest => dest.StudentCount, src => src.Students.Count)
                .Map(dest => dest.TitularPreceptorId, src => src.PreceptorAssignments
                    .Where(a => a.Role == DivisionPreceptorRole.Titular && a.EndDate == null)
                    .OrderByDescending(a => a.StartDate)
                    .Select(a => a.PreceptorId)
                    .FirstOrDefault())
                .Map(dest => dest.TitularPreceptorName, src => src.PreceptorAssignments
                    .Where(a => a.Role == DivisionPreceptorRole.Titular && a.EndDate == null)
                    .OrderByDescending(a => a.StartDate)
                    .Select(a => a.Preceptor.Surname + ", " + a.Preceptor.Name)
                    .FirstOrDefault())
                .Map(dest => dest.SubstituteAssignmentId, src => src.PreceptorAssignments
                    .Where(a => a.Role == DivisionPreceptorRole.Suplente
                        && a.EndDate == null)
                    .OrderByDescending(a => a.StartDate)
                    .Select(a => (int?)a.Id)
                    .FirstOrDefault())
                .Map(dest => dest.SubstitutePreceptorId, src => src.PreceptorAssignments
                    .Where(a => a.Role == DivisionPreceptorRole.Suplente
                        && a.EndDate == null)
                    .OrderByDescending(a => a.StartDate)
                    .Select(a => a.PreceptorId)
                    .FirstOrDefault())
                .Map(dest => dest.SubstitutePreceptorName, src => src.PreceptorAssignments
                    .Where(a => a.Role == DivisionPreceptorRole.Suplente
                        && a.EndDate == null)
                    .OrderByDescending(a => a.StartDate)
                    .Select(a => a.Preceptor.Surname + ", " + a.Preceptor.Name)
                    .FirstOrDefault())
                .Map(dest => dest.SubstituteStartDate, src => src.PreceptorAssignments
                    .Where(a => a.Role == DivisionPreceptorRole.Suplente
                        && a.EndDate == null)
                    .OrderByDescending(a => a.StartDate)
                    .Select(a => (DateOnly?)a.StartDate)
                    .FirstOrDefault());

            config.NewConfig<Preceptor, PreceptorOptionDto>()
                .Map(dest => dest.Id, src => src.PersonId)
                .Map(dest => dest.Name, src => src.Surname + ", " + src.Name);

            config.NewConfig<DivisionPreceptorAssignment, DivisionPreceptorAssignmentDto>()
                .Map(dest => dest.PreceptorName, src => src.Preceptor.Surname + ", " + src.Preceptor.Name);
        }
    }
}
