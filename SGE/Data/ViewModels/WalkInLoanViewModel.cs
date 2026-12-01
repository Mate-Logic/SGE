using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario de préstamo en el momento (sin reserva): el EMATP lo entrega ya a un profesor.
    /// </summary>
    public class WalkInLoanViewModel
    {
        [Required(ErrorMessage = "Elegí el profesor.")]
        public string? ProfessorId { get; set; }
        public TimeOnly FinishTime { get; set; } = TimeOnly.FromDateTime(DateTime.Now.AddHours(2));
        [Required(ErrorMessage = "Indicá el curso.")]
        [StringLength(50)]
        public string? SchoolGrade { get; set; }
        public IEnumerable<int> AssetIds { get; set; } = new List<int>();
    }
}
