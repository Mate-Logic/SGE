using SGE.Data.Models.Personal;

namespace SGE.Data.Models.People
{
    /// <summary>
    /// Adulto responsable de uno o más estudiantes: tutor legal, familiar o persona autorizada a
    /// retirarlo. El nivel y el vínculo con cada estudiante se guardan en <see cref="StudentResponsible"/>.
    /// </summary>
    public class Responsible : Person
    {
        /// <summary>Estudiantes a cargo, con el nivel y el vínculo con cada uno.</summary>
        public List<StudentResponsible> StudentLinks { get; set; } = new();
    }
}
