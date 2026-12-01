using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    /// <summary>
    /// Estado del préstamo. Se guarda como número: no cambiar los valores existentes.
    /// </summary>
    public enum LoanStatus
    {
        /// <summary>Reservado: todavía no se entregó.</summary>
        [Display(Name = "Reservado")]
        Pending = 0,
        /// <summary>Entregado: hay netbooks u objetos afuera.</summary>
        [Display(Name = "Entregado")]
        Busy = 1,
        /// <summary>Devuelto: volvió todo.</summary>
        [Display(Name = "Devuelto")]
        Returned = 2,
        [Display(Name = "Cancelado")]
        Cancelled = 3,
        /// <summary>La reserva pasó sin que se retirara.</summary>
        [Display(Name = "No retirado")]
        NotPickedUp = 4
    }
}
