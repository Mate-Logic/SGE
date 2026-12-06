using SGE.Data.Models.Personal;

namespace SGE.Data.Models
{
    /// <summary>Año lectivo de la secundaria, cargado por el equipo directivo.</summary>
    public class SchoolYear
    {
        public int Id { get; set; }

        public int Number { get; set; }

        public List<Division> Divisions { get; set; } = new();
        public List<Student> Students { get; set; } = new();
    }
}
