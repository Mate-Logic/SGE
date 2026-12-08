using System.ComponentModel.DataAnnotations;
using SGE.Data.Enums;
using SGE.Shared;

namespace SGE.Data.ViewModels
{
    /// <summary>Formulario para agregar o editar un responsable de un estudiante.</summary>
    public class ResponsibleFormViewModel
    {
        [Required(ErrorMessage = "Ingresá el DNI.")]
        [RegularExpression(@"^[0-9]{6,9}$", ErrorMessage = "El DNI tiene que tener solo números (entre 6 y 9).")]
        public string Dni
        {
            get => dni;
            set => dni = DocumentNumber.Normalize(value);
        }

        private string dni = string.Empty;

        [Required(ErrorMessage = "Ingresá el nombre.")]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá el apellido.")]
        [StringLength(255)]
        public string Surname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá el celular.")]
        [Phone(ErrorMessage = "El celular no es válido.")]
        [StringLength(30, ErrorMessage = "El celular puede tener hasta 30 caracteres.")]
        public string? CellPhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [StringLength(255)]
        public string? Email
        {
            get => email;
            set => email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private string? email;

        public ResponsibleLevel Level { get; set; } = ResponsibleLevel.LegalGuardian;
        public ResponsibleRelationship Relationship { get; set; } = ResponsibleRelationship.Mother;
    }
}
