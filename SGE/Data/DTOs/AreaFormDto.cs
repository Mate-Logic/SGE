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
        /// <summary>Ancho en metros. Se carga junto con el largo, o ninguno de los dos.</summary>
        public decimal? Width { get; set; }
        /// <summary>Largo en metros.</summary>
        public decimal? Length { get; set; }
        public string? Category { get; set; }
        public int? OrientationId { get; set; }
        public string? OrientationName { get; set; }
    }
}
