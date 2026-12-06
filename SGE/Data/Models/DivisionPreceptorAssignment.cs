using SGE.Data.Enums;
using SGE.Data.Models.Personal;

namespace SGE.Data.Models
{
    /// <summary>Período histórico en que un preceptor fue titular o suplente de una división.</summary>
    public class DivisionPreceptorAssignment
    {
        public int Id { get; set; }

        public int DivisionId { get; set; }
        public Division Division { get; set; } = null!;

        public string PreceptorId { get; set; } = string.Empty;
        public Person Preceptor { get; set; } = null!;

        public DivisionPreceptorRole Role { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}
