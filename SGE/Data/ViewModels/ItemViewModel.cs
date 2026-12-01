using SGE.Data.Enums;
using SGE.Data.Models.Categories;

namespace SGE.Data.ViewModels
{
    public class ItemViewModel
    {
        public int ID { get; set; }
        /// <summary>
        /// Tipo de Objeto (Consumible o No Consumible)
        /// </summary>
        public TypeItem Type { get; set; }
        /// <summary>
        /// Nombre del Objeto
        /// </summary>
        public string Name { get; set; } = null!;
        /// <summary>
        /// Codigo del Objeto
        /// </summary>
        public string Code { get; set; } = null!;
        /// <summary>
        /// Descripción del Objeto
        /// </summary>
        public string? Description { get; set; }
        /// <summary>
        /// Categoria del Objeto
        /// </summary>
        public string? Category { get; set; }
        /// <summary>
        /// ID de la Imagen relacionada con el Item
        /// </summary>
        public int? IdImageItem { get; set; }
        /// <summary>
        /// Orientación dueña del objeto (su depósito). Null: uso general, está en todos los depósitos.
        /// </summary>
        public int? OrientationId { get; set; }
        public string? OrientationName { get; set; }
        /// <summary>
        /// Nombre con el depósito al que pertenece, para elegir el objeto en un préstamo
        /// </summary>
        public string DisplayName => OrientationName is null ? Name : $"{Name} · {OrientationName}";
        /// <summary>
        /// URL de la Imagen relacionada con el Item
        /// </summary>
        public string ImageUrl => IdImageItem.HasValue ? $"/api/Images/{IdImageItem}" : "/Images/ImageNotFound.png";
    }
}
