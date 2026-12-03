namespace SGE.Shared
{
    /// <summary>
    /// Valores iniciales de los datos de la escuela, de la sección "School" de appsettings.json
    /// (o de variables de entorno / user secrets). Se usan hasta que el administrador guarda los
    /// datos desde Administración → Configuración (entidad SchoolSettings); a partir de ahí mandan
    /// los de la base. Las pantallas y los servicios los leen con ISchoolSettingsService, no con
    /// IOptions&lt;SchoolOptions&gt;.
    /// </summary>
    public class SchoolOptions
    {
        public const string SectionName = "School";

        /// <summary>Nombre completo de la escuela.</summary>
        public string Name { get; set; } = "Escuela de Educación Secundaria Técnica";

        /// <summary>Nombre corto o sigla que se muestra en la cabecera y el pie de página.</summary>
        public string ShortName { get; set; } = "Escuela Técnica";

        /// <summary>Descripción breve que aparece en el pie de página. Opcional.</summary>
        public string? Description { get; set; }

        /// <summary>Localidad y provincia. Opcional.</summary>
        public string? Location { get; set; }

        /// <summary>Teléfono de contacto. Opcional.</summary>
        public string? Phone { get; set; }

        /// <summary>Correo electrónico de contacto. Opcional.</summary>
        public string? Email { get; set; }

        /// <summary>URL de la página de Facebook. Opcional.</summary>
        public string? FacebookUrl { get; set; }

        /// <summary>URL del perfil de Instagram. Opcional.</summary>
        public string? InstagramUrl { get; set; }

        /// <summary>Cantidad de años de la secundaria técnica (por ejemplo 6 o 7).</summary>
        public int SchoolYears { get; set; } = 7;

        /// <summary>Año desde el que el estudiante tiene orientación (antes es ciclo básico, sin orientación).</summary>
        public int OrientationStartYear { get; set; } = 4;

        /// <summary>Logo predeterminado de la escuela; el administrador puede cargar uno desde Configuración.</summary>
        public string LogoUrl { get; set; } = "Images/System_Logo.webp";
    }
}
