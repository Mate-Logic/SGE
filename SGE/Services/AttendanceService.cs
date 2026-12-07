using System.Security.Claims;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Models.People;

namespace SGE.Services
{
    /// <summary>
    /// Asistencias del personal de la escuela (entradas y salidas registradas por día).
    /// Solo los empleados (<see cref="SchoolEmployee"/>) tienen asistencias: estudiantes, tutores y
    /// administradores sin rol funcional no.
    /// </summary>
    public interface IAttendanceService
    {
        /// <summary>
        /// Días con registros del usuario conectado entre <paramref name="from"/> y <paramref name="to"/>
        /// (inclusive), ordenados por fecha. Vacío si el usuario no es empleado de la escuela.
        /// </summary>
        Task<List<AttendanceDayDto>> GetMyAttendance(DateTime from, DateTime to);
    }

    public class AttendanceService(SGEDbContext context, IMapper mapper, AuthenticationStateProvider authenticationStateProvider)
        : IAttendanceService
    {
        public async Task<List<AttendanceDayDto>> GetMyAttendance(DateTime from, DateTime to)
        {
            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            var personId = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(personId))
                return [];

            var start = from.Date;
            var end = to.Date.AddDays(1);

            var days = await context.People.OfType<SchoolEmployee>().AsNoTracking()
                .Where(e => e.PersonId == personId)
                .SelectMany(e => e.Attendances)
                .Where(a => a.Date >= start && a.Date < end)
                .OrderBy(a => a.Date)
                .ProjectToType<AttendanceDayDto>(mapper.Config)
                .ToListAsync();

            // Normalmente hay una fila por día; si hubiera más de una, se suman.
            return days
                .GroupBy(d => d.Date)
                .Select(g => g.Count() == 1 ? g.First() : new AttendanceDayDto
                {
                    Date = g.Key,
                    Entries = g.Sum(d => d.Entries),
                    Exits = g.Sum(d => d.Exits),
                    FirstRecord = g.Min(d => d.FirstRecord),
                    LastRecord = g.Max(d => d.LastRecord)
                })
                .ToList();
        }
    }
}
