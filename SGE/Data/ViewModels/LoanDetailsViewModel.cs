using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Datos de un préstamo para verlo en detalle. Del profesor solo llega el nombre completo.
    /// </summary>
    public class LoanDetailsViewModel
    {
        public TypeLoan Type { get; set; }
        public LoanStatus Status { get; set; }
        public DateTime SubmitDate { get; set; }
        public DateOnly RequiredDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        public string ProfessorName { get; set; } = string.Empty;
        /// <summary>Nombres de las netbooks u objetos prestados.</summary>
        public List<string?> Assets { get; set; } = new();
    }
}
