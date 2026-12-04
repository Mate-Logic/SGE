using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Computadora de escritorio en la pantalla del plano.
    /// </summary>
    public class PlanDesktopViewModel
    {
        /// <summary>
        /// Tamaño con que se dibuja en el plano, en metros (un puesto de trabajo). Igual que
        /// FloorPlanService.PlanDesktopSize, que lo usa para que no quede fuera del salón.
        /// </summary>
        public const decimal Size = 0.6m;

        public int Id { get; set; }
        public string? DeviceName { get; set; }
        public ComputerStatus Status { get; set; }
        public int AreaId { get; set; }
        public decimal? PlanX { get; set; }
        public decimal? PlanY { get; set; }

        /// <summary>Si alguien la acomodó en el plano (si no, se dibuja en una posición automática).</summary>
        public bool IsPlaced => PlanX.HasValue && PlanY.HasValue;

        public string DisplayName => string.IsNullOrWhiteSpace(DeviceName) ? $"PC {Id}" : DeviceName;
    }
}
