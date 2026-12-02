namespace SGE.Data.Models
{
    /// <summary>
    /// Opciones del sistema y personalización de la escuela que gestiona el administrador.
    /// Hay una sola fila; si no existe, se usan los valores por defecto de la configuración.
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
        [System.ComponentModel.DataAnnotations.MaxLength(2048)]
        public string? LogoUrl { get; set; }
    }
}
