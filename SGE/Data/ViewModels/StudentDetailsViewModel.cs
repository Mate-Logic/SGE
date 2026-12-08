using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    public class StudentDetailsViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string? Dni { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public DateOnly? BirthDate { get; set; }
        public string? Email { get; set; }
        public string? CellPhoneNumber { get; set; }
        public string? EducationalEmail { get; set; }
        public int? SchoolYearNumber { get; set; }
        public string? DivisionName { get; set; }
        public TypeShifts? Shift { get; set; }
        public string? AreaName { get; set; }
        public string? OrientationName { get; set; }
        public string? TitularPreceptorName { get; set; }
        public string? SubstitutePreceptorName { get; set; }
        public bool CanManageResponsibles { get; set; }
        public List<StudentResponsibleViewModel> Responsibles { get; set; } = new();

        public string DisplayName => $"{Surname}, {Name}";
        public string Course => FormatCourse(SchoolYearNumber, DivisionName);

        /// <summary>Edad cumplida hoy, o null si no tiene fecha de nacimiento.</summary>
        public int? Age
        {
            get
            {
                if (BirthDate is not { } birth) return null;
                var today = DateOnly.FromDateTime(DateTime.Today);
                var age = today.Year - birth.Year;
                return birth > today.AddYears(-age) ? age - 1 : age;
            }
        }

        /// <summary>Menor de 18 años: tiene que tener al menos un tutor legal.</summary>
        public bool IsMinor => Age is < 18;
        public bool HasLegalGuardian => Responsibles.Any(r => r.Level == ResponsibleLevel.LegalGuardian);

        /// <summary>«4.º A», «4.º año» (sin división) o «Sin año asignado».</summary>
        public static string FormatCourse(int? schoolYear, string? division) =>
            schoolYear is not { } year ? "Sin año asignado"
            : division is null ? $"{year}.º año"
            : $"{year}.º {division}";
    }
}
