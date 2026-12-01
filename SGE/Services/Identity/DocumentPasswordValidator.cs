using Microsoft.AspNetCore.Identity;
using SGE.Data.Models.Identity;

namespace SGE.Services.Identity
{
    /// <summary>
    /// La contraseña inicial de cada cuenta es su DNI; al cambiarla, la nueva no puede
    /// ser ni contener el DNI.
    /// </summary>
    public class DocumentPasswordValidator : IPasswordValidator<ApplicationUser>
    {
        public Task<IdentityResult> ValidateAsync(UserManager<ApplicationUser> manager, ApplicationUser user, string? password)
        {
            var document = user.UserName;
            if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(document)
                && password.Contains(document, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(IdentityResult.Failed(new IdentityError
                {
                    Code = "PasswordContainsDocument",
                    Description = "La contraseña no puede ser ni contener tu DNI."
                }));
            }
            return Task.FromResult(IdentityResult.Success);
        }
    }
}
