using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Models.SchoolArea
{
    /// <summary>
    /// Planta del edificio (por ejemplo, «Planta baja» o «Primer piso»). No tiene medidas propias:
    /// el plano de la planta es el conjunto de salones que se ubican en ella.
    /// </summary>
    public class Floor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        /// <summary>Orden en que se muestran las plantas (de menor a mayor).</summary>
        public int Order { get; set; }

        public List<Area> Areas { get; set; } = new();
    }
}
