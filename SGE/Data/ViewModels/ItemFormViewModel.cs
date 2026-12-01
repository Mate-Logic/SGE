using SGE.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario para cargar un objeto del depósito.
    /// </summary>
    public class ItemFormViewModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        /// <summary>Retornable o consumible.</summary>
        public TypeItem Type { get; set; } = TypeItem.ReturnableItem;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        /// <summary>Nombre de la categoría: si no existe, se crea al guardar.</summary>
        public string? Category { get; set; }
        /// <summary>Orientación dueña (su depósito). Null: uso general.</summary>
        public int? OrientationId { get; set; }
    }
}
