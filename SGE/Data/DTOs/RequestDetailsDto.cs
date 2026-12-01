using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Solicitud, para verla en detalle. Solo vienen cargados los datos de su tipo.
    /// </summary>
    public class RequestDetailsDto
    {
        public int Id { get; set; }
        public TypeRequest Type { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? RequestStartDate { get; set; }
        public DateTime? EstimatedCompletionDate { get; set; }
        public string? ComputerName { get; set; }
        public string? FailureDescription { get; set; }
        public FailurePreority? Preority { get; set; }
        public string? NameProgram { get; set; }
        public string? VersionProgram { get; set; }
        // Correo educativo: datos actuales de quien lo pidió
        public string? RequesterName { get; set; }
        public string? RequesterSurname { get; set; }
        public string? RequesterDni { get; set; }
        public string? RequesterEmail { get; set; }
        public string? RequesterCellPhoneNumber { get; set; }
        public TypePerson? RequesterType { get; set; }
        public TypeShifts? RequesterShift { get; set; }
        public int? RequesterSchoolYear { get; set; }
        public string? RequesterDivision { get; set; }
        public string? RequesterOrientationName { get; set; }
        public string? RequesterEducationalEmail { get; set; }
        /// <summary>Id de quien la pidió (para buscar su DNI); no se muestra</summary>
        public string? RequesterId { get; set; }
    }
}
