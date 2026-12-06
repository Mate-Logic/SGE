using System.ComponentModel.DataAnnotations;
using SGE.Data.Enums;
using SGE.Shared;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Alta o edición de un usuario. Conserva las validaciones porque UserAccountService las vuelve a
    /// comprobar en el servidor (Validator.TryValidateObject), venga de donde venga el pedido.
    /// </summary>
    public class UserFormDto : IValidatableObject
    {
        public string? Id { get; set; }

        /// <summary>DNI: es el usuario para iniciar sesión y la contraseña inicial. Solo números.</summary>
        [Required(ErrorMessage = "Ingresá el DNI.")]
        [RegularExpression(@"^[0-9]{6,9}$", ErrorMessage = "El DNI tiene que tener solo números (entre 6 y 9).")]
        public string UserName
        {
            get => userName;
            set => userName = DocumentNumber.Normalize(value);
        }

        private string userName = string.Empty;

        [Required(ErrorMessage = "Ingresá el nombre.")]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá el apellido.")]
        [StringLength(255)]
        public string Surname { get; set; } = string.Empty;

        /// <summary>Opcional. Un texto vacío se guarda como null para que no falle la validación.</summary>
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [StringLength(255)]
        public string? Email
        {
            get => email;
            set => email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private string? email;

        /// <summary>Celular, obligatorio para los tutores. Un texto vacío se guarda como null para que no falle la validación.</summary>
        [Phone(ErrorMessage = "El celular no es válido.")]
        [StringLength(30, ErrorMessage = "El celular puede tener hasta 30 caracteres.")]
        public string? CellPhoneNumber
        {
            get => cellPhoneNumber;
            set => cellPhoneNumber = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private string? cellPhoneNumber;

        /// <summary>Estudiante: división del curso (A, B, ...). Opcional.</summary>
        [StringLength(10, ErrorMessage = "La división puede tener hasta 10 caracteres.")]
        public string? Division
        {
            get => division;
            set => division = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private string? division;

        /// <summary>Fecha de nacimiento. Obligatoria para estudiantes y personal; los tutores no la tienen.</summary>
        public DateOnly? BirthDate { get; set; }

        /// <summary>Correo educativo asignado por la escuela (todos los roles salvo los tutores). Opcional.</summary>
        [EmailAddress(ErrorMessage = "El correo educativo no es válido.")]
        [StringLength(255)]
        public string? EducationalEmail
        {
            get => educationalEmail;
            set => educationalEmail = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private string? educationalEmail;

        /// <summary>Rol funcional (Directivo, Ematp, Profesor, ...). Puede quedar vacío.</summary>
        public string? FunctionalRole { get; set; }

        /// <summary>Turno del estudiante. Obligatorio si el rol es Estudiante; no tiene valor por defecto.</summary>
        public TypeShifts? Shift { get; set; }

        /// <summary>Año que cursa el estudiante. Obligatorio si el rol es Estudiante.</summary>
        public int? SchoolYear { get; set; }

        /// <summary>
        /// Estudiante: su orientación, obligatoria desde el año de inicio de la orientación (antes, vacía).
        /// EMATP: la orientación de su depósito; vacía si maneja todos los depósitos.
        /// </summary>
        public int? OrientationId { get; set; }

        /// <summary>Solo para EMATP: responsable de computadoras (ordenadores, peticiones y préstamos de netbooks).</summary>
        public bool ManagesComputers { get; set; }

        public bool IsAdmin { get; set; }

        /// <summary>Celular obligatorio para tutores y fecha de nacimiento para estudiantes y personal.</summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var needsBirthDate = !string.IsNullOrWhiteSpace(FunctionalRole) && FunctionalRole != AppRoles.Tutor;
            if (needsBirthDate && BirthDate is null)
                yield return new ValidationResult("Ingresá la fecha de nacimiento.", new[] { nameof(BirthDate) });
            if (BirthDate > DateOnly.FromDateTime(DateTime.Today))
                yield return new ValidationResult("La fecha de nacimiento no puede ser futura.", new[] { nameof(BirthDate) });
            if (FunctionalRole == AppRoles.Tutor && string.IsNullOrWhiteSpace(CellPhoneNumber))
                yield return new ValidationResult("Ingresá el celular del tutor.", new[] { nameof(CellPhoneNumber) });
        }
    }
}
