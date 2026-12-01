using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SGE.Data.Models.Personal;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan
{
    public class NetbookLoan : Loan
    {

        /// <summary>
        /// Relacion Con Netbooks (Obligatoria)
        /// </summary>
        public List<Netbook> Netbooks { get; set; } = null!;
    }
}
