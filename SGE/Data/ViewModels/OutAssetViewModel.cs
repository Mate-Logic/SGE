namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Netbook u objeto que está afuera (prestado y sin devolver).
    /// </summary>
    public class OutAssetViewModel
    {
        public int AssetId { get; set; }
        public int LoanId { get; set; }
        public int? NetbookId { get; set; }
        public int? ItemId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProfessorName { get; set; } = string.Empty;
        public string? SchoolGrade { get; set; }
        public DateOnly RequiredDate { get; set; }
        public TimeOnly FinishTime { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public int? ItemOrientationId { get; set; }
        public bool IsOverdue { get; set; }
    }
}
