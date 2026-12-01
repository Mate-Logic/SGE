using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario de reserva: netbooks por cantidad u objetos elegidos, en un día y horario.
    /// El profesor no viaja en el formulario: lo pone el servicio con el usuario conectado.
    /// </summary>
    public class LoanReservationViewModel
    {
        [Required]
        public DateOnly RequiredDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public TimeOnly StartTime { get; set; } = new(8, 0);
        public TimeOnly FinishTime { get; set; } = new(10, 0);
        [Required(ErrorMessage = "Indicá el curso.")]
        [StringLength(50)]
        public string? SchoolGrade { get; set; }
        /// <summary>Netbooks: cuántas</summary>
        public int Quantity { get; set; } = 1;
        /// <summary>Objetos: cuáles</summary>
        public IEnumerable<int> ItemIds { get; set; } = new List<int>();
    }
}
