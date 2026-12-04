namespace SGE.Data.DTOs
{
    /// <summary>
    /// Alta o edición de una planta del edificio. Id 0: planta nueva.
    /// </summary>
    public class FloorFormDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Order { get; set; }
        public decimal Width { get; set; }
        public decimal Length { get; set; }
    }
}
