using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Computadora, para listarla.
    /// </summary>
    public class ComputerDto
    {
        public int Id { get; set; }
        public TypeComputer Type { get; set; }
        public ComputerStatus Status { get; set; }
        public string? DeviceName { get; set; }
        public string? OperatingSystem { get; set; }
        /// <summary>Computadora de escritorio: salón donde está</summary>
        public string? LocationName { get; set; }
        public int? LocationId { get; set; }
    }
}
