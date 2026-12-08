using SGE.Data.Models.Personal;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    public enum TypePerson
    {
        [Display(Name = "Directivo")]
        SchoolDirector = 1,

        [Display(Name = "EMATP")]
        EMATP = 2,

        // El 3 era «Pañol», que se unificó con EMATP. No reutilizar ese valor.

        [Display(Name = "Profesor")]
        Teacher = 4,

        [Display(Name = "Alumno")]
        Student = 5,

        [Display(Name = "Empleado de la Escuela")]
        SchoolEmployee = 6,

        [Display(Name = "Preceptor")]
        Preceptor = 7,

        [Display(Name = "Secretario")]
        Secretary = 8,

        [Display(Name = "Responsable")]
        Responsible = 9
    }
}
