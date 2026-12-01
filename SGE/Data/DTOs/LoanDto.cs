using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Préstamo, para listarlo.
    /// </summary>
    public class LoanDto
    {
        public int Id { get; set; }
        public TypeLoan Type { get; set; }
        public LoanStatus Status { get; set; }
        public DateOnly RequiredDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        public string ProfessorId { get; set; } = string.Empty;
        public List<string?> Assets { get; set; } = new();
        public List<int?> ItemOrientationIds { get; set; } = new();
    }
}
