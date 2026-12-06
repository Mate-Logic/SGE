using System.ComponentModel.DataAnnotations;
using SGE.Data.Enums;
using SGE.Data.Models.Personal;
using SGE.Data.Models.SchoolArea;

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

        /// <summary>Null only for divisions imported before their classroom is configured by Dirección.</summary>
        public int? AreaId { get; set; }
        public Area? Area { get; set; }

        /// <summary>Null only for imported divisions awaiting configuration; new divisions require a shift.</summary>
        public TypeShifts? Shift { get; set; }

        public List<Student> Students { get; set; } = new();
        public List<DivisionPreceptorAssignment> PreceptorAssignments { get; set; } = new();
    }
}
