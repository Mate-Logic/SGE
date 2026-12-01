using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Datos de una solicitud para verla en detalle. Según el tipo, solo vienen cargados los datos
    /// de ese tipo (computadora, instalación, fallo o cuenta de estudiante); el resto queda en null.
    /// </summary>
    public class RequestDetailsViewModel
    {
        public int Id { get; set; }
        public TypeRequest Type { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? RequestStartDate { get; set; }
        public DateTime? EstimatedCompletionDate { get; set; }

        // Instalación o fallo: computadora
        public string? ComputerName { get; set; }

        // Reporte de fallo
        public string? FailureDescription { get; set; }
        public FailurePreority? Preority { get; set; }

        // Instalación de un programa
        public string? NameProgram { get; set; }
        public string? VersionProgram { get; set; }

        // Cuenta de estudiante
        public string? StudentName { get; set; }
        public string? StudentSurname { get; set; }
        public string? StudentEmail { get; set; }
        public string? SchoolYear { get; set; }
        public string? SchoolDivision { get; set; }
    }
}
