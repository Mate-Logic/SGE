using System.ComponentModel.DataAnnotations;

namespace SGE.Data.DTOs
{
    /// <summary>
    /// Alta del primer administrador, con su contraseña. La confirmación de la contraseña es del
    /// formulario (InitialAdminViewModel) y no viaja al servicio.
    /// </summary>
    public class InitialAdminDto : UserFormDto
    {
        [Required(ErrorMessage = "Ingresá una contraseña.")]
        public string Password { get; set; } = string.Empty;
    }
}
