using SGE.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario para cargar o editar una computadora (de escritorio o netbook).
    /// </summary>
    public class ComputerFormViewModel
    {
        public int Id { get; set; }
        [Required]
        public string? DeviceName { get; set; }
        public TypeComputer Type { get; set; }
        public ComputerStatus Status { get; set; }
        public string? OperatingSystem { get; set; }
        public string? Processor { get; set; }
        public int? RAM { get; set; }
        public int? Storage { get; set; }
        public TypeStorage TypeStorage { get; set; }
        /// <summary>Computadora de escritorio: salón donde está.</summary>
        public int? LocationId { get; set; }
        /// <summary>Netbook: modelo.</summary>
        public string? Model { get; set; }
        /// <summary>Netbook: si está disponible para prestar.</summary>
        public bool IsAvailable { get; set; }
    }
}
