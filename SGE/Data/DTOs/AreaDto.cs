namespace SGE.Data.DTOs
{
    /// <summary>
    /// Salón, para listarlo.
    /// </summary>
    public class AreaDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? CategoryName { get; set; }
        public int? ImageId { get; set; }
    }
}
