namespace SGE.Data.ViewModels
{
    public class DivisionManagementViewModel
    {
        public int Id { get; set; }
        public int SchoolYearId { get; set; }
        public int SchoolYearNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public string? TitularPreceptorId { get; set; }
        public string? TitularPreceptorName { get; set; }
        public int? SubstituteAssignmentId { get; set; }
        public string? SubstitutePreceptorId { get; set; }
        public string? SubstitutePreceptorName { get; set; }
        public DateOnly? SubstituteStartDate { get; set; }

        public string CourseName => $"{SchoolYearNumber}.º {Name}";
    }
}
