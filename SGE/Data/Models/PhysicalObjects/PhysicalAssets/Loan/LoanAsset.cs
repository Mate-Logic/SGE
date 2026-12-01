using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Request;
using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan
{
    /// <summary>
    /// Una netbook u objeto dentro de un préstamo. Está afuera desde que se entrega
    /// (<see cref="DeliveredAt"/>) hasta que se registra su devolución (<see cref="ReturnedAt"/>).
    /// Si se cambia por otra durante el préstamo, esta queda devuelta con su motivo y se agrega otra fila.
    /// </summary>
    public class LoanAsset
    {
        public int Id { get; set; }

        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        /// <summary>Netbook prestada (préstamos de netbooks)</summary>
        public int? NetbookId { get; set; }
        public Netbook? Netbook { get; set; }

        /// <summary>Objeto prestado (préstamos de objetos)</summary>
        public int? ItemId { get; set; }
        public ReturnableItem? Item { get; set; }

        /// <summary>Cuándo se entregó. Null: reservado y todavía no entregado (solo objetos).</summary>
        public DateTime? DeliveredAt { get; set; }

        /// <summary>Cuándo volvió. Null con <see cref="DeliveredAt"/> cargado: está afuera.</summary>
        public DateTime? ReturnedAt { get; set; }

        /// <summary>Por qué volvió (devolución normal, cambio por falta de batería, falla, ...)</summary>
        public LoanReturnReason? ReturnReason { get; set; }

        [StringLength(500)]
        public string? ReturnNote { get; set; }

        /// <summary>Volvió porque se cambió por otra durante el préstamo (no cuenta como devolución)</summary>
        public bool WasSwapped { get; set; }

        /// <summary>Reporte de fallo o solicitud de instalación que se creó al devolverla</summary>
        public int? RequestId { get; set; }
        public RequestEMATP? Request { get; set; }
    }
}
