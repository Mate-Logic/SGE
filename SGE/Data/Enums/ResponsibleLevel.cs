using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    /// <summary>Qué puede hacer un responsable con respecto a un estudiante.</summary>
    public enum ResponsibleLevel
    {
        /// <summary>Tiene la responsabilidad legal del estudiante y puede retirarlo.</summary>
        [Display(Name = "Tutor legal")]
        LegalGuardian = 0,

        /// <summary>Familiar de contacto: no está autorizado a retirarlo.</summary>
        [Display(Name = "Familiar")]
        Family = 1,

        /// <summary>Autorizado a retirar al estudiante, sin ser su tutor legal.</summary>
        [Display(Name = "Autorizado a retirar")]
        PickupAuthorized = 2
    }
}
