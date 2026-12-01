using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    /// <summary>
    /// Por qué volvió una netbook u objeto prestado. Se guarda como número: no cambiar los valores existentes.
    /// </summary>
    public enum LoanReturnReason
    {
        /// <summary>Devolución normal, sin problemas.</summary>
        [Display(Name = "Devuelta")]
        Normal = 0,
        /// <summary>Se cambió porque no tenía batería.</summary>
        [Display(Name = "Sin batería")]
        NoBattery = 1,
        /// <summary>Se cambió porque le faltaba un programa (se crea una solicitud de instalación).</summary>
        [Display(Name = "Falta un programa")]
        MissingProgram = 2,
        /// <summary>Volvió con una falla (se crea un reporte de fallo).</summary>
        [Display(Name = "Con falla")]
        Failure = 3,
        [Display(Name = "Otro motivo")]
        Other = 4
    }
}
