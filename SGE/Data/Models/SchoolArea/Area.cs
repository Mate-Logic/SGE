using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;
using SGE.Data.Enums;
using SGE.Data.Models;
using SGE.Data.Models.Categories;
using SGE.Data.Models.Images;
using SGE.Data.Models.SchoolArea.Assets;

namespace SGE.Data.Models.SchoolArea
{
    /// <summary>
    /// Representa un área dentro de la escuela.
    /// </summary>
    public class Area
    {
        public int Id { get; set; }

        /// <summary>
        /// Nombre del área (por ejemplo, "INFO3", "Biblioteca", "Audiovisuales")
        /// </summary>
        [Required]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Ubicación en el edificio
        /// </summary>
        [Required]
        public string Location { get; set; } = null!;

        /// <summary>
        /// Indica si el área es de uso común o privada
        /// </summary>
        [Required]
        public TypeArea AreaType { get; set; }

        /// <summary>
        /// Representa la categoría del área.
        /// </summary>
        public AreaCategory? Category  { get; set; }

        /// <summary>
        /// Imagen del área.
        /// </summary>
        public AreaImage_Area? ImageArea { get; set; }

        /// <summary>
        /// Orientación a la que está dedicada el área (opcional; sin valor = de uso general)
        /// </summary>
        public int? OrientationId { get; set; }

        public Orientation? Orientation { get; set; }

        /// <summary>
        /// Información sobre la reservabilidad del área (si aplica).
        /// </summary>
        public ReservableArea? ReservableInfo { get; set; }
    }
}
