using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    public class ComputerViewModel
    {
        public int ID { get; set; }
        public TypeComputer Type {get; set;}
        public ComputerStatus Status { get; set; }
        public string? DeviceName { get; set; }
        public string? OperatingSystem { get; set; }
        /// <summary>Computadora de escritorio: salón donde está</summary>
        public string? LocationName { get; set; }
        public int? LocationId { get; set; }
        /// <summary>
        /// Imagen según el tipo de computadora (dato de presentación: se calcula, no viene del servicio)
        /// </summary>
        public string Logo => Type == TypeComputer.Computer ? "Images/Logo_Desktop.png" : "Images/Logo_Netbook.png";
    }
}
