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
        public ProfileImage_Person? ProfileImage { get; set; }
    }
}
