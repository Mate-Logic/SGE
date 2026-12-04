namespace SGE.Data.DTOs
{
    /// <summary>
    /// Alta o cambio de nombre de una planta. Id 0: planta nueva.
    /// </summary>
    public class FloorFormDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
