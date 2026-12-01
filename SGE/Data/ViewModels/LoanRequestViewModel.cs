using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario para pedir un préstamo de netbooks o de objetos.
    /// El profesor que lo pide no viaja en el formulario: lo toma el servicio del usuario conectado.
    /// </summary>
    public class LoanRequestViewModel
    {
        [Required]
        public DateOnly RequiredDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        /// <summary>Ids de las netbooks u objetos pedidos.</summary>
        [Required]
        public IEnumerable<int> AssetIds { get; set; } = new List<int>();
    }
}
