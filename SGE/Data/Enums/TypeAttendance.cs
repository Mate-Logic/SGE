using SGE.Data.Models.Personal;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    public enum TypeAttendance
    {
        [Display(Name = "Entrada")]
        Entry,
        [Display(Name = "Salida")]
        Exit
    }
}
