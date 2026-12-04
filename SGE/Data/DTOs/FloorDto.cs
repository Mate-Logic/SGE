namespace SGE.Data.DTOs
{
    /// <summary>
    /// Planta del edificio, para elegirla y dibujar su plano.
    /// </summary>
    public class FloorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
        public decimal Width { get; set; }
        public decimal Length { get; set; }
    }
}
