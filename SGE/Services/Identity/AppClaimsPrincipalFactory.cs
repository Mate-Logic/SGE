using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SGE.Data.Models.Identity;
using SGE.Shared;

namespace SGE.Services.Identity
{
    /// <summary>
    /// Agrega a la sesión el nombre y el apellido del usuario (ClaimTypes.GivenName y ClaimTypes.Surname),
    /// que usan las páginas, y la marca de cambio de contraseña obligatorio.
    /// El Id (ClaimTypes.NameIdentifier), el correo y los roles los agrega Identity.
    /// </summary>
    public class AppClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> options)
        : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, options)
    {
        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim(ClaimTypes.GivenName, user.Name));
            identity.AddClaim(new Claim(ClaimTypes.Surname, user.Surname));
            if (user.MustChangePassword)
            {
                identity.AddClaim(new Claim(AppClaimTypes.MustChangePassword, "true"));
            }
            return identity;
        }
    }
}
