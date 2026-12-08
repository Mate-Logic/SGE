using SGE.Data.Enums;
using SGE.Data.Models.Personal;

namespace SGE.Data.Models.People
{
    /// <summary>
    /// Vínculo entre un estudiante y un responsable: un estudiante puede tener varios responsables y
    /// un responsable puede tener varios estudiantes a cargo. Cada vínculo tiene su propio nivel
    /// (tutor legal, familiar o autorizado a retirar) y parentesco.
    /// </summary>
    public class StudentResponsible
    {
        public string StudentId { get; set; } = null!;
        public Student Student { get; set; } = null!;

        public string ResponsibleId { get; set; } = null!;
        public Responsible Responsible { get; set; } = null!;

        public ResponsibleLevel Level { get; set; }
        public ResponsibleRelationship Relationship { get; set; }
    }
}
