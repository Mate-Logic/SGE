using SGE.Data.Enums;
using SGE.Data.Models;
using SGE.Data.Models.People;

namespace SGE.Data.Models.Personal
{
    public class Student : Person
    {
        public TypeShifts Shift { get; set; }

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
        /// Tutores a cargo (madre, padre o adulto responsable). Un estudiante menor de 18 años
        /// tiene que tener al menos uno; desde los 18 puede no tener (por ejemplo, PLAN FINES).
        /// </summary>
        public List<Tutor> Tutors { get; set; } = new();
    }
}
