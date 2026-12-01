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
    }
}
