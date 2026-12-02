using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Models;
using SGE.Shared;

namespace SGE.Services
{
    public interface ISchoolSettingsService
    {
        /// <summary>Opciones actuales; usa SchoolOptions cuando todavía no hay configuración guardada.</summary>
        Task<SchoolSettingsDto> GetAsync();
        Task UpdateAsync(SchoolSettingsDto settings);
        Task<string> UpdateLogoUrlAsync(string logoUrl);
        Task<string> ResetLogoAsync();
    }

    /// <summary>
    /// Opciones del sistema y logo elegido por el administrador. Se guardan en caché
    /// porque se consultan desde varias páginas y layouts.
    /// </summary>
    public class SchoolSettingsService(
        IDbContextFactory<SGEDbContext> contextFactory,
        IMemoryCache cache,
        IOptions<SchoolOptions> school) : ISchoolSettingsService
    {
        private const string CacheKey = "SGE:SchoolSettings";
        private static readonly SemaphoreSlim CacheLoadLock = new(1, 1);

        public async Task<SchoolSettingsDto> GetAsync()
        {
            if (cache.TryGetValue(CacheKey, out var cached) && cached is SchoolSettingsDto cachedSettings)
                return Copy(cachedSettings);

            await CacheLoadLock.WaitAsync();
            try
            {
                if (cache.TryGetValue(CacheKey, out cached) && cached is SchoolSettingsDto existingSettings)
                    return Copy(existingSettings);

                await using var context = await contextFactory.CreateDbContextAsync();
                var stored = await context.SchoolSettings.AsNoTracking()
                    .Select(s => new { s.EducationalEmailRequestsEnabled, s.LogoUrl })
                    .FirstOrDefaultAsync();

                var settings = new SchoolSettingsDto
                {
                    EducationalEmailRequestsEnabled = stored?.EducationalEmailRequestsEnabled ?? false,
                    LogoUrl = string.IsNullOrWhiteSpace(stored?.LogoUrl) ? school.Value.LogoUrl : stored.LogoUrl
                };
                cache.Set(CacheKey, settings, new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(12) });
                return Copy(settings);
            }
            finally
            {
                CacheLoadLock.Release();
            }
        }

        private static SchoolSettingsDto Copy(SchoolSettingsDto settings)
        {
            return new SchoolSettingsDto
            {
                EducationalEmailRequestsEnabled = settings.EducationalEmailRequestsEnabled,
                LogoUrl = settings.LogoUrl
            };
        }

        public async Task UpdateAsync(SchoolSettingsDto settings)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var row = await context.SchoolSettings.FirstOrDefaultAsync();
            if (row is null)
            {
                row = new SchoolSettings();
                context.SchoolSettings.Add(row);
            }

            row.EducationalEmailRequestsEnabled = settings.EducationalEmailRequestsEnabled;
            await context.SaveChangesAsync();
            cache.Remove(CacheKey);
        }

        public async Task<string> UpdateLogoUrlAsync(string logoUrl)
        {
            if (string.IsNullOrWhiteSpace(logoUrl)
                || logoUrl.Length > 2048
                || !Uri.TryCreate(logoUrl, UriKind.Absolute, out var uri)
                || uri.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidDataException("Ingresá una URL HTTPS válida que apunte directamente a la imagen del logo.");
            }

            await using var context = await contextFactory.CreateDbContextAsync();
            var row = await context.SchoolSettings.FirstOrDefaultAsync();
            if (row is null)
            {
                row = new SchoolSettings();
                context.SchoolSettings.Add(row);
            }

            row.LogoUrl = uri.AbsoluteUri;
            await context.SaveChangesAsync();
            cache.Remove(CacheKey);
            return row.LogoUrl;
        }

        public async Task<string> ResetLogoAsync()
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var row = await context.SchoolSettings.FirstOrDefaultAsync();
            if (row is not null)
            {
                row.LogoUrl = null;
                await context.SaveChangesAsync();
            }

            cache.Remove(CacheKey);
            return school.Value.LogoUrl;
        }

    }
}
