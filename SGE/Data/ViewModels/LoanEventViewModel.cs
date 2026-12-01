using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Algo que pasó en un préstamo (historial).
    /// </summary>
    public class LoanEventViewModel
    {
        public LoanEventType Type { get; set; }
        public DateTime At { get; set; }
        public string PerformedByName { get; set; } = string.Empty;
        public string? Detail { get; set; }
        public int? RequestId { get; set; }
    }
}
