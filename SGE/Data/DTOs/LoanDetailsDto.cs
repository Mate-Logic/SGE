using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Préstamo, para verlo en detalle. Del profesor solo viaja el nombre completo.
    /// </summary>
    public class LoanDetailsDto
    {
        public TypeLoan Type { get; set; }
        public LoanStatus Status { get; set; }
        public DateTime SubmitDate { get; set; }
        public DateOnly RequiredDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        public string ProfessorName { get; set; } = string.Empty;
        public List<string?> Assets { get; set; } = new();
    }
}
