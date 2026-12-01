using Microsoft.Identity.Client;
using SGE.Data.Models.Personal;
using SGE.Data.Models.SchoolArea;
using System.ComponentModel.DataAnnotations.Schema;
using SGE.Data.Models.PhysicalObjects;

namespace SGE.Data.Models.PhysicalObjects
{
    public class Desktop : Computer
    {
        public int? LocationId { get; set; }
        [ForeignKey(nameof(LocationId))]
        public Area? Location { get; set; }
        public ComputerMonitor? Monitor { get; set; }
    }
}
