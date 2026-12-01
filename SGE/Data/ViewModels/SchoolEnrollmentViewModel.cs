namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Inscripción a la escuela, para verla y editarla.
    /// </summary>
    public class SchoolEnrollmentViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string GoogleFormLink { get; set; } = string.Empty;
    }
}
