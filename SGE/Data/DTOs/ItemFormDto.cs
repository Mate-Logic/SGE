using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Alta de un objeto del depósito.
    /// </summary>
    public class ItemFormDto
    {
        public string Name { get; set; } = string.Empty;
        public TypeItem Type { get; set; }
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public int? OrientationId { get; set; }
    }
}
