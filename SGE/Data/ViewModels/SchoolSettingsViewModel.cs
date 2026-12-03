namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Datos de la escuela y opciones del sistema, para mostrarlos en las pantallas.
    /// </summary>
    public class SchoolSettingsViewModel
    {
        /// <summary>Si los estudiantes pueden pedir su correo educativo.</summary>
        public bool EducationalEmailRequestsEnabled { get; set; }

        /// <summary>Ruta efectiva del logo de la escuela.</summary>
        public string LogoUrl { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public int SchoolYears { get; set; }
        public int OrientationStartYear { get; set; }

        /// <summary>Texto del pie de página: la descripción o, si no hay, el nombre completo.</summary>
        public string FooterText => string.IsNullOrWhiteSpace(Description) ? Name : Description;

        public bool HasContactInfo =>
            !string.IsNullOrWhiteSpace(Location) || !string.IsNullOrWhiteSpace(Phone) || !string.IsNullOrWhiteSpace(Email);

        public bool HasSocialLinks =>
            !string.IsNullOrWhiteSpace(FacebookUrl) || !string.IsNullOrWhiteSpace(InstagramUrl);
    }
}
