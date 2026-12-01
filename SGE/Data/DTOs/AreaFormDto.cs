using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Alta o edición de un salón.
    /// </summary>
    public class AreaFormDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public TypeArea AreaType { get; set; }
        public string? Category { get; set; }
        public int? OrientationId { get; set; }
        public string? OrientationName { get; set; }
    }
}
