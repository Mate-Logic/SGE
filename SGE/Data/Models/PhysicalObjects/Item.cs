using SGE.Data.Enums;
using SGE.Data.Models.Categories;
using SGE.Data.Models.Images;

namespace SGE.Data.Models.PhysicalObjects
{
    public abstract class Item
    {
        public int Id { get; set; }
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
        /// Orientación dueña del objeto: es el depósito (del EMATP de esa orientación) donde se guarda.
        /// Si queda vacía, el objeto es de uso general y aparece en el depósito de todas las orientaciones.
        /// </summary>
        public int? OrientationId { get; set; }
        public Orientation? Orientation { get; set; }
        /// <summary>
        /// Categoria del Objeto
        /// </summary>
        public ItemCategory? Category { get; set; }
        /// <summary>
        /// Propiedad para definir si se debe devolver un elemento
        /// </summary>
        public abstract bool RequiresReturn { get; }
        /// <summary>
        /// Imagen del Objeto
        /// </summary>
        public ItemImage_Item? ItemImage { get; set; }
    }
}
