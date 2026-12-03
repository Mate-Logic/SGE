using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Models
{
    /// <summary>
    /// Datos de la escuela, opciones del sistema y personalización que gestiona el administrador
    /// desde Administración → Configuración. Hay una sola fila; si no existe, o si un dato
    /// quedó vacío (null), se usan los valores iniciales de la sección "School" de la configuración
    /// (<see cref="SGE.Shared.SchoolOptions"/>).
    /// </summary>
    public class SchoolSettings
    {
        public int Id { get; set; }

        /// <summary>
        /// Si los estudiantes pueden pedir su correo educativo. Desactivado por defecto: no todas las
        /// escuelas tienen correos educativos.
        /// </summary>
        public bool EducationalEmailRequestsEnabled { get; set; }

        /// <summary>Ruta del logo cargado por el administrador. Null usa SchoolOptions.LogoUrl.</summary>
        [MaxLength(2048)]
        public string? LogoUrl { get; set; }

        /// <summary>
        /// Si el administrador ya guardó los datos de la escuela. Mientras sea false se usan los de
        /// SchoolOptions; a partir de ahí mandan los de esta fila (un dato opcional vacío no se muestra).
        /// </summary>
        public bool ProfileCustomized { get; set; }

        /// <summary>Nombre completo de la escuela.</summary>
        [MaxLength(200)]
        public string? Name { get; set; }

        /// <summary>Nombre corto o sigla.</summary>
        [MaxLength(60)]
        public string? ShortName { get; set; }

        /// <summary>Descripción breve del pie de página.</summary>
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>Localidad y provincia.</summary>
        [MaxLength(200)]
        public string? Location { get; set; }

        /// <summary>Teléfono de contacto.</summary>
        [MaxLength(50)]
        public string? Phone { get; set; }

        /// <summary>Correo electrónico de contacto.</summary>
        [MaxLength(255)]
        public string? Email { get; set; }

        /// <summary>URL de la página de Facebook.</summary>
        [MaxLength(500)]
        public string? FacebookUrl { get; set; }

        /// <summary>URL del perfil de Instagram.</summary>
        [MaxLength(500)]
        public string? InstagramUrl { get; set; }

        /// <summary>Cantidad de años de la secundaria técnica.</summary>
        public int? SchoolYears { get; set; }

        /// <summary>Año desde el que el estudiante tiene orientación.</summary>
        public int? OrientationStartYear { get; set; }
    }
}
