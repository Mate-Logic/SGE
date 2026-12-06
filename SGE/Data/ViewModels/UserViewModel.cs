using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Usuario, para el listado de la pantalla de administración de usuarios.
    /// </summary>
    public class UserViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? CellPhoneNumber { get; set; }
        public string? FunctionalRole { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsLocked { get; set; }
        public bool MustChangePassword { get; set; }
        public TypeShifts? Shift { get; set; }
        public int? SchoolYearId { get; set; }
        public int? SchoolYear { get; set; }
        public int? DivisionId { get; set; }
        public string? Division { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? EducationalEmail { get; set; }
        public int? OrientationId { get; set; }
        public string? OrientationName { get; set; }
        public bool ManagesComputers { get; set; }
    }
}
