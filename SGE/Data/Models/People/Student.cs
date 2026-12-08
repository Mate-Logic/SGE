using SGE.Data.Models;
using SGE.Data.Models.People;

namespace SGE.Data.Models.Personal
{
    public class Student : Person
    {
        /// <summary>Año que cursa. Puede quedar sin asignar hasta completar la inscripción.</summary>
        public int? SchoolYearId { get; set; }
        public SchoolYear? SchoolYear { get; set; }

        /// <summary>División dentro del año; puede quedar sin asignar.</summary>
        public int? DivisionId { get; set; }
        public Division? Division { get; set; }

        /// <summary>
        /// Orientación elegida. Solo desde el año de inicio de la orientación (Administración → Configuración, por defecto 4.º);
        /// en los años anteriores (ciclo básico) queda vacía.
        /// </summary>
        public int? OrientationId { get; set; }

        public Orientation? Orientation { get; set; }

        /// <summary>
        /// Responsables (tutores legales, familiares y autorizados a retirar), con el nivel y el
        /// vínculo de cada uno. Un estudiante menor de 18 años tiene que tener al menos un tutor legal;
        /// desde los 18 puede no tener responsables (por ejemplo, PLAN FINES).
        /// </summary>
        public List<StudentResponsible> ResponsibleLinks { get; set; } = new();
    }
}
