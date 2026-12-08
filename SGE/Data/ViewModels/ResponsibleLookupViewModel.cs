using SGE.Data.DTOs;

namespace SGE.Data.ViewModels
{
    public class ResponsibleLookupViewModel
    {
        public ResponsibleLookupStatus Status { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? CellPhoneNumber { get; set; }
        public string? Email { get; set; }

        public string DisplayName => $"{Surname}, {Name}";
    }
}
