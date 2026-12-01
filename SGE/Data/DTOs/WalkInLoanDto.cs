namespace SGE.Data.DTOs
{
    /// <summary>
    /// Préstamo en el momento, sin reserva: se entrega ya.
    /// </summary>
    public class WalkInLoanDto
    {
        public string? ProfessorId { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        public List<int> AssetIds { get; set; } = new();
    }
}
