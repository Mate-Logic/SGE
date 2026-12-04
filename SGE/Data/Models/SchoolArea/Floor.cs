using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SGE.Data.Models.SchoolArea
{
    /// <summary>
    /// Planta del edificio (por ejemplo, «Planta baja» o «Primer piso»). Es el lienzo del plano:
    /// los salones se ubican dentro con su rectángulo, en metros desde la esquina superior izquierda.
    /// </summary>
    public class Floor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        /// <summary>Orden en que se muestran las plantas (de menor a mayor).</summary>
        public int Order { get; set; }

        /// <summary>Ancho de la planta en metros (eje horizontal del plano).</summary>
        [Precision(6, 2)]
        public decimal Width { get; set; }

        /// <summary>Largo de la planta en metros (eje vertical del plano).</summary>
        [Precision(6, 2)]
        public decimal Length { get; set; }

        public List<Area> Areas { get; set; } = new();
    }
}
