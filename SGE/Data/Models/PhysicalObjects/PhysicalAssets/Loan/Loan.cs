using SGE.Data.Enums;
using SGE.Data.Models.Personal;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan
{
    /// <summary>
    /// Préstamo de netbooks o de objetos del depósito: se reserva, se entrega, puede tener cambios y se
    /// devuelve. Todo lo que pasa queda en <see cref="Events"/>.
    /// </summary>
    public abstract class Loan
    {
        public int Id { get; set; }
        public TypeLoan Type { get; set; }

        /// <summary>
        /// Estado del préstamo
        /// </summary>
        public LoanStatus Status { get; set; }
        /// <summary>
        /// Fecha en la que se pidió el préstamo
        /// </summary>
        public DateTime SubmitDate { get; set; }

        /// <summary>
        /// Día del préstamo
        /// </summary>
        public DateOnly RequiredDate { get; set; }

        /// <summary>
        /// Hora de inicio del préstamo
        /// </summary>
        public TimeOnly StartTime { get; set; }

        /// <summary>
        /// Hora en la que se tiene que devolver
        /// </summary>
        public TimeOnly FinishTime { get; set; }

        /// <summary>
        /// Grado y División del curso en el que se usa el préstamo
        /// </summary>
        public string? SchoolGrade { get; set; }

        /// <summary>
        /// Netbooks: cantidad reservada (las netbooks concretas se eligen al entregar).
        /// Objetos: null (se reservan objetos concretos, en <see cref="Assets"/>).
        /// </summary>
        public int? Quantity { get; set; }

        /// <summary>
        /// FK de Relacion con Profesor (Obligatoria)
        /// </summary>
        public string ProfessorId { get; set; } = null!;

        /// <summary>
        /// Profesor que pidió el préstamo
        /// </summary>
        [ForeignKey(nameof(ProfessorId))]
        public Professor Professor { get; set; } = null!;

        /// <summary>Netbooks u objetos del préstamo (reservados, entregados y devueltos)</summary>
        public List<LoanAsset> Assets { get; set; } = new();

        /// <summary>Historial del préstamo</summary>
        public List<LoanEvent> Events { get; set; } = new();
    }
}
