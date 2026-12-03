using System.ComponentModel.DataAnnotations;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario de los datos de la escuela (Administración → Configuración).
    /// SchoolSettingsService vuelve a validar los datos en el servidor.
    /// </summary>
    public class SchoolProfileFormViewModel
    {
        [Required(ErrorMessage = "Ingresá el nombre de la escuela.")]
        [StringLength(200, ErrorMessage = "El nombre puede tener hasta 200 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá el nombre corto o la sigla.")]
        [StringLength(60, ErrorMessage = "El nombre corto puede tener hasta 60 caracteres.")]
        public string ShortName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción puede tener hasta 500 caracteres.")]
        public string? Description { get; set; }

        [StringLength(200, ErrorMessage = "La localidad puede tener hasta 200 caracteres.")]
        public string? Location { get; set; }

        [StringLength(50, ErrorMessage = "El teléfono puede tener hasta 50 caracteres.")]
        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [StringLength(255)]
        public string? Email
        {
            get => email;
            set => email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private string? email;

        [Url(ErrorMessage = "Ingresá la dirección completa (https://...).")]
        [StringLength(500)]
        public string? FacebookUrl
        {
            get => facebookUrl;
            set => facebookUrl = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private string? facebookUrl;

        [Url(ErrorMessage = "Ingresá la dirección completa (https://...).")]
        [StringLength(500)]
        public string? InstagramUrl
        {
            get => instagramUrl;
            set => instagramUrl = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private string? instagramUrl;

        [Range(1, 10, ErrorMessage = "La cantidad de años tiene que estar entre 1 y 10.")]
        public int SchoolYears { get; set; }

        [Range(1, 10, ErrorMessage = "El año de inicio de la orientación tiene que estar entre 1 y 10.")]
        public int OrientationStartYear { get; set; }
    }
}
