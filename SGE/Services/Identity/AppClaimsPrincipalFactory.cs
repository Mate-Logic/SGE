using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SGE.Data;
using SGE.Data.Models.Identity;
using SGE.Data.Models.Personal;
using SGE.Shared;

namespace SGE.Services.Identity
{
    /// <summary>
    /// Agrega a la sesión el nombre y el apellido del usuario (ClaimTypes.GivenName y ClaimTypes.Surname),
    /// que usan las páginas, la marca de cambio de contraseña obligatorio y, para los EMATP, la
    /// orientación de su depósito y si son responsables de computadoras (lo que pide la política
    /// <see cref="AppPolicies.GestionComputadoras"/>).
    /// El Id (ClaimTypes.NameIdentifier), el correo y los roles los agrega Identity.
    /// </summary>
    public class AppClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> options,
        SGEDbContext context)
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
            if (identity.HasClaim(identity.RoleClaimType, AppRoles.Ematp))
            {
                var ematp = await context.People.OfType<EMATP>().AsNoTracking()
                    .Where(e => e.PersonId == user.Id)
                    .Select(e => new { e.ManagesComputers, e.OrientationId })
                    .SingleOrDefaultAsync();
                if (ematp?.ManagesComputers == true)
                    identity.AddClaim(new Claim(AppClaimTypes.ManagesComputers, "true"));
                if (ematp?.OrientationId is { } orientationId)
                    identity.AddClaim(new Claim(AppClaimTypes.EmatpOrientation, orientationId.ToString()));
            }
            return identity;
        }
    }
}
