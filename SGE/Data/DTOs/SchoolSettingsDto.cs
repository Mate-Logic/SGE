namespace SGE.Data.DTOs
{
    /// <summary>
    /// Datos efectivos de la escuela y opciones del sistema: lo que guardó el administrador o, si
    /// todavía no lo hizo, los valores iniciales de la sección "School" de la configuración.
    /// </summary>
    public class SchoolSettingsDto
    {
        /// <summary>Si los estudiantes pueden pedir su correo educativo.</summary>
        public bool EducationalEmailRequestsEnabled { get; set; }

        /// <summary>Logo efectivo de la escuela, o el predeterminado de SchoolOptions.</summary>
        public string LogoUrl { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }

        /// <summary>Cantidad de años de la secundaria técnica.</summary>
        public int SchoolYears { get; set; }

        /// <summary>Año desde el que el estudiante tiene orientación.</summary>
        public int OrientationStartYear { get; set; }
    }
}
