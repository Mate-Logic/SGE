using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Salón, para verlo en detalle.
    /// </summary>
    public class AreaDetailsDto
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public TypeArea AreaType { get; set; }
        public decimal? Width { get; set; }
        public decimal? Length { get; set; }
        public string? CategoryName { get; set; }
        public string? OrientationName { get; set; }
        public int? ImageId { get; set; }
    }
}
