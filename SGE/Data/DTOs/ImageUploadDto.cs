using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Imagen subida, para guardarla asociada a un salón, un objeto o una persona.
    /// </summary>
    public class ImageUploadDto
    {
        public TypeImage ImageType { get; set; }
        public string? ImageName { get; set; }
        public string TypeFile { get; set; } = string.Empty;
        public byte[] ImageContent { get; set; } = [];
        public int ReferenceId { get; set; }
        public string? PersonId { get; set; }
    }
}
