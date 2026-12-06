using SGE.Data.Models.Personal;

namespace SGE.Data.Models.People
{
    /// <summary>Madre, padre o adulto responsable de un estudiante.</summary>
    public class Tutor : Person
    {
        /// <summary>Estudiantes a cargo.</summary>
        public List<Student> Students { get; set; } = new();
    }
}
