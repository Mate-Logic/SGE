using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using SGE.Data.Enums;
using SGE.Data.Models;
using SGE.Data.Models.People;

namespace SGE.Data.Models.Personal
{
    /// <summary>
    /// Encargado de medios de apoyo técnico-pedagógico (también hace de pañol). Maneja el depósito
    /// de su orientación (por ejemplo, el pañol de Electromecánica); los que tienen
    /// <see cref="ManagesComputers"/> además son responsables de las computadoras (ordenadores,
    /// peticiones, cuentas escolares y préstamos de netbooks).
    /// </summary>
    public class EMATP : SchoolEmployee
    {
        /// <summary>Responsable de computadoras. Lo configura un administrador en la ficha del usuario.</summary>
        public bool ManagesComputers { get; set; }

        /// <summary>
        /// Orientación cuyo depósito maneja. Si queda vacía, maneja los depósitos de todas las orientaciones.
        /// </summary>
        public int? OrientationId { get; set; }

        public Orientation? Orientation { get; set; }
    }
}
