using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Detalle de un préstamo: datos, netbooks u objetos e historial.
    /// </summary>
    public class LoanDetailsViewModel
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
        public List<LoanAssetViewModel> Assets { get; set; } = new();
        public List<LoanEventViewModel> Events { get; set; } = new();
        public bool IsOverdue { get; set; }
        /// <summary>Entregadas, sin contar las que se cambiaron por otra</summary>
        public int DeliveredCount => Assets.Count(a => a.DeliveredAt != null && !a.WasSwapped);
        public int ReturnedCount => Assets.Count(a => a.DeliveredAt != null && !a.WasSwapped && a.ReturnedAt != null);
    }
}
