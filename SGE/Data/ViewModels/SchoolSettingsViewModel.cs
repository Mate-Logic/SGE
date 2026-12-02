namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Opciones del sistema, para la pantalla de configuración.
    /// </summary>
    public class SchoolSettingsViewModel
    {
        /// <summary>Si los estudiantes pueden pedir su correo educativo.</summary>
        public bool EducationalEmailRequestsEnabled { get; set; }

        /// <summary>Ruta efectiva del logo de la escuela.</summary>
        public string LogoUrl { get; set; } = string.Empty;
    }
}
