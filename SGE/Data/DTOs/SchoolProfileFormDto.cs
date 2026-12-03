namespace SGE.Data.DTOs
{
    /// <summary>
    /// Datos de la escuela que edita el administrador: identidad, contacto, redes y plan de estudios.
    /// </summary>
    public class SchoolProfileFormDto
    {
        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public int SchoolYears { get; set; }
        public int OrientationStartYear { get; set; }
    }
}
