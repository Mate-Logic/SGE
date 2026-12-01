namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Devolución de una netbook u objeto prestado.
    /// </summary>
    public class ReturnAssetViewModel
    {
        public int LoanAssetId { get; set; }
        /// <summary>Volvió con un problema (netbooks: se crea un reporte de fallo)</summary>
        public bool HasProblem { get; set; }
        public string? ProblemDescription { get; set; }
    }
}
