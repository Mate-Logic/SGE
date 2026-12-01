namespace SGE.Data.DTOs
{
    /// <summary>
    /// Reserva de un préstamo: netbooks por cantidad u objetos elegidos.
    /// </summary>
    public class LoanReservationDto
    {
        public DateOnly RequiredDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        /// <summary>Netbooks: cuántas</summary>
        public int Quantity { get; set; }
        /// <summary>Objetos: cuáles</summary>
        public List<int> ItemIds { get; set; } = new();
    }
}
