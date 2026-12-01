using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SGE.Data.Models.Personal;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan
{
    public class ItemLoan: Loan
    {
        /// <summary>
        /// Relacion Con Objetos Retornables (Obligatorio)
        /// </summary>
        public List<ReturnableItem> Items { get; set; } = null!;
    }
}
