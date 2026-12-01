namespace SGE.Data.DTOs
{
    /// <summary>
    /// Pedido de un préstamo de netbooks u objetos. El profesor lo pone el servicio.
    /// </summary>
    public class LoanRequestDto
    {
        public DateOnly RequiredDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        public List<int> AssetIds { get; set; } = new();
    }
}
