using System.ComponentModel.DataAnnotations;
using SGE.Data.Enums;
using SGE.Data.Models;
using SGE.Data.Models.People;

namespace SGE.Data.Models.Personal
{
    public class Student : Person
    {
        public TypeShifts Shift { get; set; }

        /// <summary>Año que cursa (1.º, 2.º, ...). El máximo se configura en Administración → Configuración.</summary>
        public int? SchoolYear { get; set; }

        /// <summary>
        /// Orientación elegida. Solo desde el año de inicio de la orientación (Administración → Configuración, por defecto 4.º);
        /// en los años anteriores (ciclo básico) queda vacía.
        /// </summary>
        public int? OrientationId { get; set; }

        public Orientation? Orientation { get; set; }

        /// <summary>División del curso (A, B, ...). Opcional.</summary>
        [StringLength(10)]
        public string? Division { get; set; }

        /// <summary>Fecha de nacimiento. Obligatoria para los estudiantes.</summary>
        public DateOnly? BirthDate { get; set; }

        /// <summary>
        /// Tutores a cargo (madre, padre o adulto responsable). Un estudiante menor de 18 años
        /// tiene que tener al menos uno; desde los 18 puede no tener (por ejemplo, PLAN FINES).
        /// </summary>
        public List<Tutor> Tutors { get; set; } = new();
    }
}
