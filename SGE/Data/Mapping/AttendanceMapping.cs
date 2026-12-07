using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.People.PeopleAssets;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de las asistencias del personal (<see cref="Attendance"/>): un día con sus registros de entrada y salida.
    /// </summary>
    public class AttendanceMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Día de asistencia → DTO: los registros se cuentan en la consulta (se traducen a SQL).
            config.NewConfig<Attendance, AttendanceDayDto>()
                .Map(dest => dest.Date, src => src.Date.Date)
                .Map(dest => dest.Entries, src => src.Records.Count(r => r.Type == TypeAttendance.Entry))
                .Map(dest => dest.Exits, src => src.Records.Count(r => r.Type == TypeAttendance.Exit))
                .Map(dest => dest.FirstRecord, src => src.Records.Min(r => (DateTime?)r.Time))
                .Map(dest => dest.LastRecord, src => src.Records.Max(r => (DateTime?)r.Time));

            // DTO → pantalla: coinciden por nombre.
            config.NewConfig<AttendanceDayDto, AttendanceDayViewModel>();
        }
    }
}
