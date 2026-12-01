using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Datos de una computadora para verla (detalle en la gestión y página pública del QR).
    /// Solo trae lo que se muestra: la ubicación llega como nombre, sin la entidad del salón.
    /// </summary>
    public class ComputerDetailsViewModel
    {
        public string? DeviceName { get; set; }
        public TypeComputer Type { get; set; }
        public ComputerStatus Status { get; set; }
        public string? OperatingSystem { get; set; }
        public string? Processor { get; set; }
        public int? RAM { get; set; }
        public int? Storage { get; set; }
        public TypeStorage TypeStorage { get; set; }
        /// <summary>Computadora de escritorio: nombre del salón donde está (null si no tiene).</summary>
        public string? LocationName { get; set; }
        /// <summary>Netbook: modelo.</summary>
        public string? Model { get; set; }
        /// <summary>Netbook: si está disponible para prestar.</summary>
        public bool IsAvailable { get; set; }
    }
}
