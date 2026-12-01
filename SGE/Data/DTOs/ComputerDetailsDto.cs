using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Computadora, para verla en detalle.
    /// </summary>
    public class ComputerDetailsDto
    {
        public string? DeviceName { get; set; }
        public TypeComputer Type { get; set; }
        public ComputerStatus Status { get; set; }
        public string? OperatingSystem { get; set; }
        public string? Processor { get; set; }
        public int? RAM { get; set; }
        public int? Storage { get; set; }
        public TypeStorage TypeStorage { get; set; }
        public string? LocationName { get; set; }
        public string? Model { get; set; }
        public bool IsAvailable { get; set; }
    }
}
