namespace SGE.Data.DTOs
{
    /// <summary>
    /// Salón nuevo creado desde el editor del plano: nombre y rectángulo en la planta (metros).
    /// </summary>
    public class PlanAreaFormDto
    {
        public int FloorId { get; set; }
        public string? Name { get; set; }
        public decimal PlanX { get; set; }
        public decimal PlanY { get; set; }
        public decimal Width { get; set; }
        public decimal Length { get; set; }
    }
}
