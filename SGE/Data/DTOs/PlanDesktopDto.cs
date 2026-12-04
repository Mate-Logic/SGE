using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Computadora de escritorio para el plano: el salón donde está y su posición dentro de él.
    /// </summary>
    public class PlanDesktopDto
    {
        public int Id { get; set; }
        public string? DeviceName { get; set; }
        public ComputerStatus Status { get; set; }
        public int AreaId { get; set; }
        public decimal? PlanX { get; set; }
        public decimal? PlanY { get; set; }
    }
}
