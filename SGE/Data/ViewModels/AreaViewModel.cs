using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    public class AreaViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string Location { get; set; } = string.Empty;
        public TypeArea AreaType { get; set; }
        public decimal? Width { get; set; }
        public decimal? Length { get; set; }
        public string? CategoryName { get; set; }
        public int? OrientationId { get; set; }
        public string? OrientationName { get; set; }
        public int? ImageId { get; set; }

        /// <summary>Medidas para mostrar («8 × 6 m (48 m²)»), o null si no se cargaron.</summary>
        public string? Dimensions => Width is { } width && Length is { } length
            ? $"{width:0.##} × {length:0.##} m ({width * length:0.##} m²)"
            : null;

        /// <summary>
        /// URL de la foto del salón: el navegador la pide directo a /api/Images/{id}
        /// </summary>
        public string ImageUrl => ImageId.HasValue ? $"/api/Images/{ImageId}" : "/Images/ImageNotFound.png";
    }
}
