using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    /// <summary>
    /// Lo que pasó en un préstamo (historial). Se guarda como número: no cambiar los valores existentes.
    /// </summary>
    public enum LoanEventType
    {
        [Display(Name = "Reservado")]
        Reserved = 0,
        [Display(Name = "Entregado")]
        Delivered = 1,
        [Display(Name = "Cambio")]
        Swapped = 2,
        [Display(Name = "Devolución")]
        Returned = 3,
        [Display(Name = "Devuelto completo")]
        Completed = 4,
        [Display(Name = "Cancelado")]
        Cancelled = 5,
        [Display(Name = "No retirado")]
        NotPickedUp = 6
    }
}
