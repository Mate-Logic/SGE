using SGE.Data.Enums;

namespace SGE.Data.DTOs
{
    /// <summary>Responsable de un estudiante, con su nivel y su vínculo.</summary>
    public class StudentResponsibleDto
    {
        /// <summary>Id de la persona responsable.</summary>
        public string Id { get; set; } = string.Empty;
        /// <summary>DNI: el usuario de la cuenta (lo completa el servicio).</summary>
        public string? Dni { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? CellPhoneNumber { get; set; }
        public string? Email { get; set; }
        public ResponsibleLevel Level { get; set; }
        public ResponsibleRelationship Relationship { get; set; }
    }
}
