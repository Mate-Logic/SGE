namespace SGE.Data.DTOs
{
    /// <summary>
    /// Inscripción a la escuela.
    /// </summary>
    public class SchoolEnrollmentDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string GoogleFormLink { get; set; } = string.Empty;
    }
}
