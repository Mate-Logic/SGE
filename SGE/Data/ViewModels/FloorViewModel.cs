namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Planta del edificio en la pantalla del plano.
    /// </summary>
    public class FloorViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
        public decimal Width { get; set; }
        public decimal Length { get; set; }
    }
}
