using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    public class DivisionPreceptorAssignmentViewModel
    {
        public int Id { get; set; }
        public DivisionPreceptorRole Role { get; set; }
        public string PreceptorName { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }

        public string RoleName => Role == DivisionPreceptorRole.Titular ? "Titular" : "Suplente";
    }
}
