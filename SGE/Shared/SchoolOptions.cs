namespace SGE.Shared
{
    /// <summary>
    /// Datos de la escuela que usa el sistema. Se configuran en la sección "School"
    /// de appsettings.json (o con variables de entorno / user secrets), para que el
    /// mismo SGE sirva a cualquier escuela técnica sin cambiar el código.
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

        public bool HasContactInfo =>
            !string.IsNullOrWhiteSpace(Location) || !string.IsNullOrWhiteSpace(Phone) || !string.IsNullOrWhiteSpace(Email);

        public bool HasSocialLinks =>
            !string.IsNullOrWhiteSpace(FacebookUrl) || !string.IsNullOrWhiteSpace(InstagramUrl);
    }
}
