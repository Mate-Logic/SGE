namespace SGE.Data.DTOs
{
    /// <summary>
    /// Salón para el plano: sus medidas y, si ya se ubicó, la planta y la posición.
    /// </summary>
    public class PlanAreaDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public decimal? Width { get; set; }
        public decimal? Length { get; set; }
        public int? FloorId { get; set; }
        public decimal? PlanX { get; set; }
        public decimal? PlanY { get; set; }
    }
}
