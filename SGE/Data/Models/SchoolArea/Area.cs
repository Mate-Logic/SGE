using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;
using Microsoft.EntityFrameworkCore;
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
        /// Ancho del área en metros (opcional). Con el largo forma el rectángulo del área en el plano;
        /// se cargan los dos o ninguno.
        /// </summary>
        [Precision(6, 2)]
        public decimal? Width { get; set; }

        /// <summary>
        /// Largo del área en metros (opcional; se carga junto con el ancho).
        /// </summary>
        [Precision(6, 2)]
        public decimal? Length { get; set; }

        /// <summary>
        /// Planta del plano donde está el salón. Null: todavía no se ubicó en el plano.
        /// Solo se puede ubicar si tiene ancho y largo.
        /// </summary>
        public int? FloorId { get; set; }

        public Floor? Floor { get; set; }

        /// <summary>Posición en la planta: metros desde el borde izquierdo hasta la esquina del salón.</summary>
        [Precision(6, 2)]
        public decimal? PlanX { get; set; }

        /// <summary>Posición en la planta: metros desde el borde superior hasta la esquina del salón.</summary>
        [Precision(6, 2)]
        public decimal? PlanY { get; set; }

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
