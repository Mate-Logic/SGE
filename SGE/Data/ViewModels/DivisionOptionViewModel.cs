using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    public class DivisionOptionViewModel
    {
        public int Id { get; set; }
        public int SchoolYearId { get; set; }
        public int SchoolYearNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? AreaId { get; set; }
        public string? AreaName { get; set; }
        public TypeShifts? Shift { get; set; }

        public bool IsConfigured => AreaId.HasValue && Shift.HasValue;
    }
}
