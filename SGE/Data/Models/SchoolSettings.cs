namespace SGE.Data.Models
{
    /// <summary>
    /// Opciones del sistema que cada escuela activa o desactiva desde Administración → Configuración.
    /// Hay una sola fila (si no existe, se usan los valores por defecto). Los datos fijos de la escuela
    /// (nombre, logo, contacto) no van acá: están en la sección «School» de la configuración (SchoolOptions).
    /// </summary>
    public class SchoolSettings
    {
        public int Id { get; set; }

        /// <summary>
        /// Si los estudiantes pueden pedir su correo educativo. Desactivado por defecto: no todas las
        /// escuelas tienen correos educativos.
        /// </summary>
        public bool EducationalEmailRequestsEnabled { get; set; }
    }
}
