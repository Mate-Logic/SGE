using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>Estudiante en el resultado del buscador.</summary>
    public class StudentSearchItemDto
    {
        public string Id { get; set; } = string.Empty;
        /// <summary>DNI: el usuario de la cuenta (lo completa el servicio).</summary>
        public string? Dni { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public int? SchoolYearNumber { get; set; }
        public string? DivisionName { get; set; }
        public TypeShifts? Shift { get; set; }
    }
}
