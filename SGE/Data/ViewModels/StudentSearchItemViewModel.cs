using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    public class StudentSearchItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string? Dni { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public int? SchoolYearNumber { get; set; }
        public string? DivisionName { get; set; }
        public TypeShifts? Shift { get; set; }

        public string DisplayName => $"{Surname}, {Name}";
        public string Course => StudentDetailsViewModel.FormatCourse(SchoolYearNumber, DivisionName);
    }
}
