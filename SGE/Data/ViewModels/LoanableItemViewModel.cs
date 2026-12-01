namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Objeto del depósito para reservar, con su disponibilidad en el horario elegido.
    /// </summary>
    public class LoanableItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int? OrientationId { get; set; }
        public string? OrientationName { get; set; }
        public bool Available { get; set; }
        public string DisplayName => $"{Name} ({Code})" + (OrientationName is null ? "" : $" · {OrientationName}");
    }
}
