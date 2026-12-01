using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Netbook del inventario con su situación (disponible o prestada).
    /// </summary>
    public class NetbookStatusViewModel
    {
        public int Id { get; set; }
        public string? DeviceName { get; set; }
        public string? Model { get; set; }
        public string? OperatingSystem { get; set; }
        public ComputerStatus Status { get; set; }
        /// <summary>Si está prestada: el préstamo, quién la tiene y hasta cuándo</summary>
        public int? OutLoanId { get; set; }
        public string? OutProfessorName { get; set; }
        public string? OutSchoolGrade { get; set; }
        public DateOnly? OutDate { get; set; }
        public TimeOnly? OutUntil { get; set; }
        public bool IsOverdue { get; set; }
    }
}
