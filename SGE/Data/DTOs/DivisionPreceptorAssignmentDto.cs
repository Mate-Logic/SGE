using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    public class DivisionPreceptorAssignmentDto
    {
        public int Id { get; set; }
        public DivisionPreceptorRole Role { get; set; }
        public string PreceptorName { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}
