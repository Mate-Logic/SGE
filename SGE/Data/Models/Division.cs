using System.ComponentModel.DataAnnotations;
using SGE.Data.Models.Personal;

namespace SGE.Data.Models
{
    /// <summary>División de un año, por ejemplo «A» en 4.º año.</summary>
    public class Division
    {
        public int Id { get; set; }

        [Required, StringLength(10)]
        public string Name { get; set; } = string.Empty;

        public int SchoolYearId { get; set; }
        public SchoolYear SchoolYear { get; set; } = null!;

        public List<Student> Students { get; set; } = new();
        public List<DivisionPreceptorAssignment> PreceptorAssignments { get; set; } = new();
    }
}
