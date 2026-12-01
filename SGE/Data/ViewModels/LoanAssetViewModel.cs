using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Netbook u objeto dentro de un préstamo.
    /// </summary>
    public class LoanAssetViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? NetbookId { get; set; }
        public int? ItemId { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public LoanReturnReason? ReturnReason { get; set; }
        public string? ReturnNote { get; set; }
        public int? RequestId { get; set; }
        public bool WasSwapped { get; set; }
        public bool IsOut => DeliveredAt != null && ReturnedAt == null;
    }
}
