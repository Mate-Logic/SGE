using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;

namespace SGE.Data.Models.PhysicalObjects
{
    public class Netbook : Computer
    {
        public string? Model { get; set; }

        /// <summary>Préstamos en los que estuvo (está prestada si alguno no tiene devolución)</summary>
        public List<LoanAsset> LoanAssets { get; set; } = new();
    }
}
