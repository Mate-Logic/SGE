using System.ComponentModel.DataAnnotations;
using SGE.Data.Enums;
using SGE.Data.Models;

namespace SGE.Data.Models.Personal
{
    public class Student : Person
    {
        public TypeShifts Shift { get; set; }

        /// <summary>Año que cursa (1.º, 2.º, ...). El máximo se configura en School:SchoolYears.</summary>
        public int? SchoolYear { get; set; }

        /// <summary>
        /// Orientación elegida. Solo desde el año configurado en School:OrientationStartYear (por defecto 4.º);
        /// en los años anteriores (ciclo básico) queda vacía.
        /// </summary>
        public int? OrientationId { get; set; }

        public Orientation? Orientation { get; set; }

        /// <summary>División del curso (A, B, ...). Opcional.</summary>
        [StringLength(10)]
        public string? Division { get; set; }    }
}
