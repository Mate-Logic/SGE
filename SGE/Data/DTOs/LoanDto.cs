using SGE.Data.Enums;
using SGE.Shared;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Préstamo, para las listas (reservas, préstamos del profesor).
    /// </summary>
    public class LoanDto
    {
        public int Id { get; set; }
        public TypeLoan Type { get; set; }
        public LoanStatus Status { get; set; }
        public DateOnly RequiredDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly FinishTime { get; set; }
        public string? SchoolGrade { get; set; }
        public string ProfessorId { get; set; } = string.Empty;
        public string ProfessorName { get; set; } = string.Empty;
        /// <summary>Netbooks: cantidad reservada</summary>
        public int? Quantity { get; set; }
        /// <summary>Entregadas (sin contar las cambiadas) y cuántas de ellas volvieron</summary>
        public int DeliveredCount { get; set; }
        public int ReturnedCount { get; set; }
        /// <summary>Nombres de los objetos reservados o entregados (préstamos de objetos)</summary>
        public List<string> AssetNames { get; set; } = new();
        /// <summary>Orientación (depósito) de cada objeto; null = uso general. Define qué EMATP lo gestiona.</summary>
        public List<int?> ItemOrientationIds { get; set; } = new();
        /// <summary>Entregado y con algo afuera después de la hora de devolución</summary>
        public bool IsOverdue { get; set; }
        /// <summary>Reservado y ya pasó su horario sin retirarse</summary>
        public bool IsExpired { get; set; }
    }
}
