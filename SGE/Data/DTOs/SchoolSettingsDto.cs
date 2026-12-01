namespace SGE.Data.DTOs
{
    /// <summary>
    /// Opciones del sistema que el administrador activa o desactiva.
    /// </summary>
    public class SchoolSettingsDto
    {
        /// <summary>Si los estudiantes pueden pedir su correo educativo.</summary>
        public bool EducationalEmailRequestsEnabled { get; set; }
    }
}
