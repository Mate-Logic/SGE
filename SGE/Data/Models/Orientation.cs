using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Models
{
    /// <summary>
    /// Orientación (especialidad) de la escuela técnica, por ejemplo «Informática» o «Electromecánica».
    /// Cada escuela carga las suyas desde Administración → Orientaciones.
    /// </summary>
    public class Orientation
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Las orientaciones desactivadas no se ofrecen para nuevos estudiantes ni salones.</summary>
        public bool IsActive { get; set; } = true;
    }
}
