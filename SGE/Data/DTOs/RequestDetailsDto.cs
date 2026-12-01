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
        public string? StudentName { get; set; }
        public string? StudentSurname { get; set; }
        public string? StudentEmail { get; set; }
        public string? SchoolYear { get; set; }
        public string? SchoolDivision { get; set; }
    }
}
