using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;

namespace SGE.Data.Models.PhysicalObjects
{
    public class ReturnableItem : Item
    {
        // Los artículos retornables requieren devolución
        public override bool RequiresReturn => true;

        /// <summary>Préstamos en los que estuvo o está reservado</summary>
        public List<LoanAsset> LoanAssets { get; set; } = new();
    }
}
