namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Salón en la pantalla del plano.
    /// </summary>
    public class PlanAreaViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public decimal? Width { get; set; }
        public decimal? Length { get; set; }
        public int? FloorId { get; set; }
        public decimal? PlanX { get; set; }
        public decimal? PlanY { get; set; }

        /// <summary>Si tiene ancho y largo (sin medidas no se puede ubicar en el plano).</summary>
        public bool HasDimensions => Width.HasValue && Length.HasValue;

        /// <summary>Si está ubicado en alguna planta.</summary>
        public bool IsPlaced => FloorId.HasValue && PlanX.HasValue && PlanY.HasValue && HasDimensions;

        /// <summary>Medidas para mostrar («8 × 6 m»), o null si no se cargaron.</summary>
        public string? Dimensions => Width is { } width && Length is { } length
            ? $"{width:0.##} × {length:0.##} m"
            : null;

        /// <summary>Si el rectángulo de este salón se pisa con el de otro de la misma planta.</summary>
        public bool Overlaps(PlanAreaViewModel other) =>
            IsPlaced && other.IsPlaced && other.Id != Id && other.FloorId == FloorId
            && PlanX < other.PlanX + other.Width && other.PlanX < PlanX + Width
            && PlanY < other.PlanY + other.Length && other.PlanY < PlanY + Length;
    }
}
