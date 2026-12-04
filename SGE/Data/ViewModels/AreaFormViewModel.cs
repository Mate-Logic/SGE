using SGE.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario para cargar o editar un salón.
    /// </summary>
    public class AreaFormViewModel
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Location { get; set; }
        public TypeArea AreaType { get; set; }
        /// <summary>Ancho en metros (opcional, junto con el largo).</summary>
        [Range(MinMeters, MaxMeters, ErrorMessage = "Tiene que estar entre 0,5 y 1000 metros.")]
        public decimal? Width { get; set; }
        /// <summary>Largo en metros (opcional, junto con el ancho).</summary>
        [Range(MinMeters, MaxMeters, ErrorMessage = "Tiene que estar entre 0,5 y 1000 metros.")]
        public decimal? Length { get; set; }

        public const double MinMeters = 0.5;
        public const double MaxMeters = 1000;

        /// <summary>Si se cargó solo una de las dos medidas (hay que cargar las dos o ninguna).</summary>
        public bool HasPartialDimensions => Width.HasValue != Length.HasValue;
        /// <summary>Nombre de la categoría: si no existe, se crea al guardar.</summary>
        public string? Category { get; set; }
        /// <summary>Orientación del salón. Null: uso general.</summary>
        public int? OrientationId { get; set; }
        /// <summary>
        /// Nombre de la orientación actual. Al editar, permite mostrarla aunque esté desactivada.
        /// </summary>
        public string? OrientationName { get; set; }
    }
}
