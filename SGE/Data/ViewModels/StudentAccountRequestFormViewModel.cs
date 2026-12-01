using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario público para pedir la cuenta de estudiante.
    /// </summary>
    public class StudentAccountRequestFormViewModel
    {
        [Required]
        public string? StudentName { get; set; }
        [Required]
        public string? StudentSurname { get; set; }
        [Required]
        public string? StudentEmail { get; set; }
        [Required]
        public string? StudentCellPhoneNumber { get; set; }
        [Required]
        public string? SchoolYear { get; set; }
        [Required]
        public string? SchoolDivision { get; set; }
        [Required]
        public int? DNI { get; set; }
    }
}
