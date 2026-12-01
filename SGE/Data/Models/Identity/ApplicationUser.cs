using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SGE.Data.Models.Identity
{
    /// <summary>
    /// Cuenta local del sistema. El usuario (UserName) es el DNI, solo números; el correo es opcional.
    /// Si el usuario tiene un rol funcional, existe una Person con el mismo Id (PersonId).
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(255)]
        public string Surname { get; set; } = string.Empty;

        /// <summary>Obliga a cambiar la contraseña en el próximo inicio de sesión (contraseñas temporales).</summary>
        public bool MustChangePassword { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
