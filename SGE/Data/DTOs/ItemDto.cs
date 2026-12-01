using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Objeto del depósito, para listarlo o verlo.
    /// </summary>
    public class ItemDto
    {
        public int Id { get; set; }
        public TypeItem Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public int? ImageId { get; set; }
        public int? OrientationId { get; set; }
        public string? OrientationName { get; set; }
    }
}
