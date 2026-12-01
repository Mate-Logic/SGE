using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    /// <summary>
    /// Sector al que pertenece un ítem del depósito. Los valores coinciden con los que usaba
    /// el enum de orientaciones (1 = Informática, 2 = Electromecánica) para no tener que migrar datos.
    /// </summary>
    public enum ItemDepot
    {
        [Display(Name = "Sin asignar")]
        None = 0,
        [Display(Name = "Depósito de EMATP")]
        Ematp = 1,
        [Display(Name = "Pañol")]
        Panol = 2
    }
}
