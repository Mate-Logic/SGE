using SGE.Data.Models.Personal;

namespace SGE.Data.Models.People
{
    /// <summary>
    /// Vínculo entre un estudiante y un tutor: un estudiante puede tener varios tutores y un tutor
    /// puede tener varios estudiantes a cargo.
    /// </summary>
    public class StudentTutor
    {
        public string StudentId { get; set; } = null!;
        public Student Student { get; set; } = null!;

        public string TutorId { get; set; } = null!;
        public Tutor Tutor { get; set; } = null!;
    }
}
