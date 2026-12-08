using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Alta o edición de un responsable de un estudiante. Si el DNI ya es de un responsable, al
    /// agregarlo solo se crea el vínculo; si no existe, se crea también su cuenta.
    /// </summary>
    public class ResponsibleFormDto
    {
        public string Dni { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? CellPhoneNumber { get; set; }
        public string? Email { get; set; }
        public ResponsibleLevel Level { get; set; }
        public ResponsibleRelationship Relationship { get; set; }
    }
}
