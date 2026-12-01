using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Datos de un salón para verlo en detalle. La categoría y la orientación llegan como nombre.
    /// </summary>
    public class AreaDetailsViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public TypeArea AreaType { get; set; }
        public string? CategoryName { get; set; }
        public string? OrientationName { get; set; }
    }
}
