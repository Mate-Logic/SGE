namespace SGE.Data.DTOs
{
    /// <summary>
    /// Orientación con su uso, para la pantalla de administración.
    /// </summary>
    public class OrientationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int AreaCount { get; set; }
        public int StudentCount { get; set; }
        public int EmatpCount { get; set; }
        public int ItemCount { get; set; }
    }
}
