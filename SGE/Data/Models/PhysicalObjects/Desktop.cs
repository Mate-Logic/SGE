using SGE.Data.Models.Personal;
using SGE.Data.Models.SchoolArea;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using SGE.Data.Models.PhysicalObjects;

namespace SGE.Data.Models.PhysicalObjects
{
    public class Desktop : Computer
    {
        public int? LocationId { get; set; }
        [ForeignKey(nameof(LocationId))]
        public Area? Location { get; set; }

        /// <summary>
        /// Posición en el plano, en metros desde la esquina del salón (<see cref="Location"/>).
        /// Null: no se acomodó y el plano la muestra en una posición automática.
        /// </summary>
        [Precision(6, 2)]
        public decimal? PlanX { get; set; }

        /// <summary>Posición en el plano, en metros desde la esquina del salón (eje vertical).</summary>
        [Precision(6, 2)]
        public decimal? PlanY { get; set; }
        public ComputerMonitor? Monitor { get; set; }
    }
}
