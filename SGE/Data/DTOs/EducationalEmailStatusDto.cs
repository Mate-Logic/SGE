using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Datos de la persona conectada y el estado de su correo educativo.
    /// </summary>
    public class EducationalEmailStatusDto
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? Dni { get; set; }
        /// <summary>Correo personal</summary>
        public string? Email { get; set; }
        public string? CellPhoneNumber { get; set; }
        /// <summary>Rol en la escuela (estudiante, profesor, ...)</summary>
        public TypePerson TypePerson { get; set; }

        // Solo estudiantes
        public TypeShifts? Shift { get; set; }
        public int? SchoolYear { get; set; }
        public string? Division { get; set; }
        public string? OrientationName { get; set; }

        /// <summary>Correo educativo ya asignado (null si todavía no tiene)</summary>
        public string? EducationalEmail { get; set; }
        /// <summary>Solicitud pendiente o en proceso (null si no hay ninguna abierta)</summary>
        public RequestStatus? OpenRequestStatus { get; set; }
        public DateTime? OpenRequestDate { get; set; }
        public DateTime? EstimatedCompletionDate { get; set; }
    }
}
