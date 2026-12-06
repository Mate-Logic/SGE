namespace SGE.Data.DTOs
{
    public class DivisionOptionDto
    {
        public int Id { get; set; }
        public int SchoolYearId { get; set; }
        public int SchoolYearNumber { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
