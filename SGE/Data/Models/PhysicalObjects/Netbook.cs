using Microsoft.Identity.Client;
using SGE.Data.Models.Personal;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGE.Data.Models.PhysicalObjects
{
    public class Netbook : Computer
    {
        public string? Model { get; set; }
        public bool IsAvailable { get; set; }
        public List<NetbookLoan>? Loans { get; set; }
    }
}
