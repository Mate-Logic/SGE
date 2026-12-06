using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using SGE.Data.Enums;
using SGE.Data.Models.Images;

namespace SGE.Data.Models.Personal
{
    public abstract class Person
    {
        public string PersonId { get; set; } = null!;
        public TypePerson TypePerson { get; set; }
        public TypeGender Gender { get; set; }
        [Required, StringLength(255)]
        public string? Name { get; set; }
        [Required, StringLength(255)]
        public string? Surname { get; set; }
        [StringLength(255)]
        public string? Email { get; set; }
        /// <summary>Número de celular (opcional).</summary>
        [StringLength(30)]
        public string? CellPhoneNumber { get; set; }

        /// <summary>
        /// Fecha de nacimiento. Obligatoria para estudiantes y personal de la escuela;
        /// los tutores no la tienen.
        /// </summary>
        public DateOnly? BirthDate { get; set; }

        /// <summary>
        /// Correo educativo que le asignó la escuela (lo carga el EMATP al completar la solicitud, o el
        /// administrador). Vacío si no tiene.
        /// </summary>
        [StringLength(255)]
        public string? EducationalEmail { get; set; }
        public ProfileImage_Person? ProfileImage { get; set; }
    }
}
