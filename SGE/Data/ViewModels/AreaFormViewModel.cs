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
