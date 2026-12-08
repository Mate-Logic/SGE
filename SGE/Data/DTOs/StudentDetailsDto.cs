using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>Datos de un estudiante para el buscador, con su curso y sus responsables.</summary>
    public class StudentDetailsDto
    {
        public string Id { get; set; } = string.Empty;
        /// <summary>DNI: el usuario de la cuenta (lo completa el servicio).</summary>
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
        /// <summary>Si la persona conectada está a cargo de la división del estudiante, como titular o suplente (lo completa el servicio).</summary>
        public bool CanManageResponsibles { get; set; }
        public List<StudentResponsibleDto> Responsibles { get; set; } = new();
    }
}
