using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario para crear una planta o cambiarle el nombre.
    /// </summary>
    public class FloorFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escribí el nombre de la planta.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string? Name { get; set; }
    }
}
