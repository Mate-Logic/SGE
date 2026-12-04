using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario para cargar o editar una planta del edificio.
    /// </summary>
    public class FloorFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escribí el nombre de la planta.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string? Name { get; set; }

        /// <summary>Orden en que se muestra (las de menor orden van primero).</summary>
        [Range(0, 999, ErrorMessage = "Tiene que estar entre 0 y 999.")]
        public int Order { get; set; }

        [Range(MinMeters, MaxMeters, ErrorMessage = "Tiene que estar entre 1 y 1000 metros.")]
        public decimal Width { get; set; } = 40;

        [Range(MinMeters, MaxMeters, ErrorMessage = "Tiene que estar entre 1 y 1000 metros.")]
        public decimal Length { get; set; } = 25;

        public const double MinMeters = 1;
        public const double MaxMeters = 1000;
    }
}
