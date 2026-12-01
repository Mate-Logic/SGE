using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Solicitud, para listarla.
    /// </summary>
    public class RequestDto
    {
        public int Id { get; set; }
        public TypeRequest Type { get; set; }
        public string? ShortDescription { get; set; }
        public DateTime RequestDate { get; set; }
        public RequestStatus Status { get; set; }
        public string? ProfessorId { get; set; }
    }
}
