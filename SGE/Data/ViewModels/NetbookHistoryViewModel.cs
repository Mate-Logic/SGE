using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Un préstamo en el historial de una netbook.
    /// </summary>
    public class NetbookHistoryViewModel
    {
        public int LoanId { get; set; }
        public DateOnly RequiredDate { get; set; }
        public string ProfessorName { get; set; } = string.Empty;
        public string? SchoolGrade { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public LoanReturnReason? ReturnReason { get; set; }
        public string? ReturnNote { get; set; }
        public bool WasSwapped { get; set; }
    }
}
