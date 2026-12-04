using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Salón nuevo desde el editor del plano: el rectángulo sale de lo que se dibujó (o de una
    /// posición libre) y se completa el nombre.
    /// </summary>
    public class PlanAreaFormViewModel
    {
        public int FloorId { get; set; }

        [Required(ErrorMessage = "Escribí el nombre del salón.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string? Name { get; set; }

        public decimal PlanX { get; set; }
        public decimal PlanY { get; set; }

        [Range(0.5, 1000, ErrorMessage = "Tiene que estar entre 0,5 y 1000 metros.")]
        public decimal Width { get; set; } = 6;

        [Range(0.5, 1000, ErrorMessage = "Tiene que estar entre 0,5 y 1000 metros.")]
        public decimal Length { get; set; } = 5;
    }
}
