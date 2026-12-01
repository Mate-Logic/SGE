using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Cambio de una netbook u objeto prestado por otro.
    /// </summary>
    public class SwapAssetViewModel
    {
        public int LoanAssetId { get; set; }
        public LoanReturnReason Reason { get; set; }
        public string? Note { get; set; }
        /// <summary>Falta un programa: cuál (se crea la solicitud de instalación)</summary>
        public string? ProgramName { get; set; }
        /// <summary>Netbook u objeto que se entrega en su lugar</summary>
        public int ReplacementId { get; set; }
    }
}
