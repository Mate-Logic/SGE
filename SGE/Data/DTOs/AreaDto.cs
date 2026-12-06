using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Salón, para listarlo.
    /// </summary>
    public class AreaDto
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
    }
}
