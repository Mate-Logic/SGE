using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Detalle de un préstamo: datos, netbooks u objetos e historial.
    /// </summary>
    public class LoanDetailsDto
    {
        public int Id { get; set; }
        public TypeLoan Type { get; set; }
        public LoanStatus Status { get; set; }
        public DateTime SubmitDate { get; set; }
        public DateOnly RequiredDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        public string ProfessorName { get; set; } = string.Empty;
        public int? Quantity { get; set; }
        public List<LoanAssetDto> Assets { get; set; } = new();
        public List<LoanEventDto> Events { get; set; } = new();
        public bool IsOverdue { get; set; }
    }
}
