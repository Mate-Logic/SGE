using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Models;

namespace SGE.Services
{
    public interface ISchoolSettingsService
    {
        /// <summary>Opciones actuales (sin fila guardada: los valores por defecto).</summary>
        Task<SchoolSettingsDto> GetAsync();
        Task UpdateAsync(SchoolSettingsDto settings);
    }

    /// <summary>
    /// Opciones del sistema que activa o desactiva el administrador. Se leen en muchas pantallas
    /// (por ejemplo, el inicio), así que se guardan en caché y se invalidan al cambiarlas.
    /// </summary>
    public class SchoolSettingsService(SGEDbContext context, IMemoryCache cache) : ISchoolSettingsService
    {
        private const string CacheKey = "SGE:SchoolSettings";

        public async Task<SchoolSettingsDto> GetAsync()
        {
            var enabled = await cache.GetOrCreateAsync(CacheKey, async _ =>
                await context.SchoolSettings.AsNoTracking()
                    .Select(s => (bool?)s.EducationalEmailRequestsEnabled)
                    .FirstOrDefaultAsync() ?? false);

            // Un objeto nuevo en cada llamada: el de la caché no se comparte
            return new SchoolSettingsDto { EducationalEmailRequestsEnabled = enabled };
        }

        public async Task UpdateAsync(SchoolSettingsDto settings)
        {
            var row = await context.SchoolSettings.FirstOrDefaultAsync();
            if (row == null)
            {
                row = new SchoolSettings();
                context.SchoolSettings.Add(row);
            }
            row.EducationalEmailRequestsEnabled = settings.EducationalEmailRequestsEnabled;
            await context.SaveChangesAsync();
            cache.Remove(CacheKey);
        }
    }
}
