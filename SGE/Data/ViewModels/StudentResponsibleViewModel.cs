using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    public class StudentResponsibleViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string? Dni { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? CellPhoneNumber { get; set; }
        public string? Email { get; set; }
        public ResponsibleLevel Level { get; set; }
        public ResponsibleRelationship Relationship { get; set; }

        public string DisplayName => $"{Surname}, {Name}";
    }
}
