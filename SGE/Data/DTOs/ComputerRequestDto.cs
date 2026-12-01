using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Solicitud sobre una computadora (instalación o fallo). La computadora y el profesor los pone el servicio.
    /// </summary>
    public class ComputerRequestDto
    {
        public TypeRequest Type { get; set; }
        public string? ShortDescription { get; set; }
        public string? FailureDescription { get; set; }
        public FailurePreority Preority { get; set; }
        public string? NameProgram { get; set; }
        public string? VersionProgram { get; set; }
    }
}
