using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Request;
using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan
{
    /// <summary>
    /// Algo que pasó en un préstamo (reserva, entrega, cambio, devolución, ...). Los eventos no se
    /// modifican ni se borran: son el historial que muestra el detalle del préstamo.
    /// </summary>
    public class LoanEvent
    {
        public int Id { get; set; }

        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        public LoanEventType Type { get; set; }

        public DateTime At { get; set; }

        /// <summary>Id del usuario que lo hizo (sin FK: el historial se conserva aunque se borre la cuenta)</summary>
        [StringLength(255)]
        public string? PerformedById { get; set; }

        /// <summary>Nombre de quien lo hizo, guardado en el momento</summary>
        [StringLength(255)]
        public string PerformedByName { get; set; } = string.Empty;

        /// <summary>Qué netbooks u objetos, motivo, observaciones</summary>
        [StringLength(2000)]
        public string? Detail { get; set; }

        /// <summary>Reporte de fallo o solicitud de instalación relacionada</summary>
        public int? RequestId { get; set; }
        public RequestEMATP? Request { get; set; }
    }
}
