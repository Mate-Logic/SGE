namespace SGE.Data.DTOs
{
    /// <summary>
    /// Pedido de cuenta de estudiante.
    /// </summary>
    public class StudentAccountRequestDto
    {
        public string? StudentName { get; set; }
        public string? StudentSurname { get; set; }
        public string? StudentEmail { get; set; }
        public string? StudentCellPhoneNumber { get; set; }
        public string? SchoolYear { get; set; }
        public string? SchoolDivision { get; set; }
        public int? DNI { get; set; }
    }
}
