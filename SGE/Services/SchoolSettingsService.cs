using System.ComponentModel.DataAnnotations;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Models;
using SGE.Data.Models.Personal;
using SGE.Shared;

namespace SGE.Services
{
    public interface ISchoolSettingsService
    {
        /// <summary>Datos y opciones actuales; usa SchoolOptions para lo que todavía no se guardó.</summary>
        Task<SchoolSettingsDto> GetAsync();

        /// <summary>Activa o desactiva las funciones opcionales del sistema.</summary>
        Task UpdateAsync(SchoolSettingsDto settings);

        /// <summary>Guarda los datos de la escuela (identidad, contacto, redes y plan de estudios).</summary>
        Task<OperationResult> UpdateProfileAsync(SchoolProfileFormDto profile);

        /// <summary>Vuelve a los datos de la escuela de la configuración inicial (sección "School").</summary>
        Task ResetProfileAsync();

        Task<string> UpdateLogoUrlAsync(string logoUrl);
        Task<string> ResetLogoAsync();
    }

    /// <summary>
    /// Datos de la escuela, opciones del sistema y logo elegidos por el administrador. Se guardan en
    /// caché porque se consultan desde varias páginas y layouts.
    /// </summary>
    public class SchoolSettingsService(
        IDbContextFactory<SGEDbContext> contextFactory,
        IMemoryCache cache,
        IMapper mapper,
        IOptions<SchoolOptions> school) : ISchoolSettingsService
    {
        /// <summary>Máximo de años que se puede configurar para la secundaria.</summary>
        public const int MaxSchoolYears = 10;

        private const string CacheKey = "SGE:SchoolSettings";
        private static readonly SemaphoreSlim CacheLoadLock = new(1, 1);

        public async Task<SchoolSettingsDto> GetAsync()
        {
            if (cache.TryGetValue(CacheKey, out var cached) && cached is SchoolSettingsDto cachedSettings)
                return mapper.Map<SchoolSettingsDto>(cachedSettings);

            await CacheLoadLock.WaitAsync();
            try
            {
                if (cache.TryGetValue(CacheKey, out cached) && cached is SchoolSettingsDto existingSettings)
                    return mapper.Map<SchoolSettingsDto>(existingSettings);

                await using var context = await contextFactory.CreateDbContextAsync();
                var stored = await context.SchoolSettings.AsNoTracking().FirstOrDefaultAsync();

                var settings = Combine(stored, school.Value);
                cache.Set(CacheKey, settings, new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(12) });
                return mapper.Map<SchoolSettingsDto>(settings);
            }
            finally
            {
                CacheLoadLock.Release();
            }
        }

        /// <summary>
        /// Junta la fila guardada con los valores iniciales. Mientras el administrador no guardó los
        /// datos de la escuela se usan los de la configuración; después, los suyos (un dato opcional
        /// que dejó vacío no se muestra).
        /// </summary>
        private static SchoolSettingsDto Combine(SchoolSettings? stored, SchoolOptions defaults)
        {
            var customized = stored is { ProfileCustomized: true };
            var schoolYears = customized && stored!.SchoolYears is { } years ? years : defaults.SchoolYears;
            var startYear = customized && stored!.OrientationStartYear is { } start ? start : defaults.OrientationStartYear;

            return new SchoolSettingsDto
            {
                EducationalEmailRequestsEnabled = stored?.EducationalEmailRequestsEnabled ?? false,
                LogoUrl = string.IsNullOrWhiteSpace(stored?.LogoUrl) ? defaults.LogoUrl : stored.LogoUrl,
                Name = customized && !string.IsNullOrWhiteSpace(stored!.Name) ? stored.Name : defaults.Name,
                ShortName = customized && !string.IsNullOrWhiteSpace(stored!.ShortName) ? stored.ShortName : defaults.ShortName,
                Description = Optional(customized ? stored!.Description : defaults.Description),
                Location = Optional(customized ? stored!.Location : defaults.Location),
                Phone = Optional(customized ? stored!.Phone : defaults.Phone),
                Email = Optional(customized ? stored!.Email : defaults.Email),
                FacebookUrl = Optional(customized ? stored!.FacebookUrl : defaults.FacebookUrl),
                InstagramUrl = Optional(customized ? stored!.InstagramUrl : defaults.InstagramUrl),
                SchoolYears = Math.Clamp(schoolYears, 1, MaxSchoolYears),
                OrientationStartYear = Math.Clamp(startYear, 1, Math.Clamp(schoolYears, 1, MaxSchoolYears))
            };
        }

        private static string? Optional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        public async Task UpdateAsync(SchoolSettingsDto settings)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var row = await GetOrCreateRowAsync(context);
            row.EducationalEmailRequestsEnabled = settings.EducationalEmailRequestsEnabled;
            await context.SaveChangesAsync();
            cache.Remove(CacheKey);
        }

        public async Task<OperationResult> UpdateProfileAsync(SchoolProfileFormDto profile)
        {
            profile.Name = profile.Name?.Trim() ?? string.Empty;
            profile.ShortName = profile.ShortName?.Trim() ?? string.Empty;
            profile.Description = Optional(profile.Description);
            profile.Location = Optional(profile.Location);
            profile.Phone = Optional(profile.Phone);
            profile.Email = Optional(profile.Email);
            profile.FacebookUrl = Optional(profile.FacebookUrl);
            profile.InstagramUrl = Optional(profile.InstagramUrl);

            if (Validate(profile) is { } error)
                return OperationResult.Fail(error);

            await using var context = await contextFactory.CreateDbContextAsync();

            // No dejar estudiantes en un año que deja de existir
            var highestYear = await context.People.OfType<Student>()
                .Where(s => s.SchoolYear != null)
                .MaxAsync(s => s.SchoolYear);
            if (highestYear > profile.SchoolYears)
                return OperationResult.Fail(
                    $"Hay estudiantes en {highestYear}.º año. Cambiales el año antes de reducir la secundaria a {profile.SchoolYears} años.");

            var row = await GetOrCreateRowAsync(context);
            mapper.Map(profile, row);
            row.ProfileCustomized = true;
            await context.SaveChangesAsync();
            cache.Remove(CacheKey);
            return OperationResult.Ok();
        }

        private static string? Validate(SchoolProfileFormDto profile)
        {
            if (profile.Name.Length == 0) return "Ingresá el nombre de la escuela.";
            if (profile.Name.Length > 200) return "El nombre puede tener hasta 200 caracteres.";
            if (profile.ShortName.Length == 0) return "Ingresá el nombre corto o la sigla.";
            if (profile.ShortName.Length > 60) return "El nombre corto puede tener hasta 60 caracteres.";
            if (profile.Description?.Length > 500) return "La descripción puede tener hasta 500 caracteres.";
            if (profile.Location?.Length > 200) return "La localidad puede tener hasta 200 caracteres.";
            if (profile.Phone?.Length > 50) return "El teléfono puede tener hasta 50 caracteres.";
            if (profile.Email is { } email && (email.Length > 255 || !new EmailAddressAttribute().IsValid(email)))
                return "El correo de contacto no es válido.";
            if (!IsWebUrl(profile.FacebookUrl)) return "La dirección de Facebook no es válida (https://...).";
            if (!IsWebUrl(profile.InstagramUrl)) return "La dirección de Instagram no es válida (https://...).";
            if (profile.SchoolYears < 1 || profile.SchoolYears > MaxSchoolYears)
                return $"La cantidad de años tiene que estar entre 1 y {MaxSchoolYears}.";
            if (profile.OrientationStartYear < 1)
                return "El año de inicio de la orientación tiene que ser 1.º o posterior.";
            if (profile.OrientationStartYear > profile.SchoolYears)
                return $"El año de inicio de la orientación no puede ser posterior al último año ({profile.SchoolYears}.º).";
            return null;
        }

        /// <summary>Vacío, o una dirección http/https completa de hasta 500 caracteres.</summary>
        private static bool IsWebUrl(string? url) =>
            url is null
            || (url.Length <= 500
                && Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp));

        public async Task ResetProfileAsync()
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            await context.SchoolSettings.ExecuteUpdateAsync(s => s
                .SetProperty(x => x.ProfileCustomized, false)
                .SetProperty(x => x.Name, (string?)null)
                .SetProperty(x => x.ShortName, (string?)null)
                .SetProperty(x => x.Description, (string?)null)
                .SetProperty(x => x.Location, (string?)null)
                .SetProperty(x => x.Phone, (string?)null)
                .SetProperty(x => x.Email, (string?)null)
                .SetProperty(x => x.FacebookUrl, (string?)null)
                .SetProperty(x => x.InstagramUrl, (string?)null)
                .SetProperty(x => x.SchoolYears, (int?)null)
                .SetProperty(x => x.OrientationStartYear, (int?)null));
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
            var row = await GetOrCreateRowAsync(context);
            row.LogoUrl = uri.AbsoluteUri;
            await context.SaveChangesAsync();
            cache.Remove(CacheKey);
            return row.LogoUrl;
        }

        public async Task<string> ResetLogoAsync()
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            await context.SchoolSettings.ExecuteUpdateAsync(s => s.SetProperty(x => x.LogoUrl, (string?)null));
            cache.Remove(CacheKey);
            return school.Value.LogoUrl;
        }

        private static async Task<SchoolSettings> GetOrCreateRowAsync(SGEDbContext context)
        {
            var row = await context.SchoolSettings.FirstOrDefaultAsync();
            if (row is null)
            {
                row = new SchoolSettings();
                context.SchoolSettings.Add(row);
            }
            return row;
        }
    }
}
