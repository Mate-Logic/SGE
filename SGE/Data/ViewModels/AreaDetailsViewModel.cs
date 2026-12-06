using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Datos de un salón para verlo en detalle. La categoría y la orientación llegan como nombre.
    /// </summary>
    public class AreaDetailsViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public TypeArea AreaType { get; set; }
        public decimal? Width { get; set; }
        public decimal? Length { get; set; }

        /// <summary>Medidas para mostrar («8 × 6 m (48 m²)»), o null si no se cargaron.</summary>
        public string? Dimensions => Width is { } width && Length is { } length
            ? $"{width:0.##} × {length:0.##} m ({width * length:0.##} m²)"
            : null;
        public string? CategoryName { get; set; }
        public string? OrientationName { get; set; }
        public int? ImageId { get; set; }

        /// <summary>
        /// URL de la foto del salón: el navegador la pide directo a /api/Images/{id}
        /// </summary>
        public string ImageUrl => ImageId.HasValue ? $"/api/Images/{ImageId}" : "/Images/ImageNotFound.png";
    }
}
