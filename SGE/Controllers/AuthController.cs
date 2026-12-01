using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SGE.Data.Models.Identity;

namespace SGE.Controllers
{
    [Route("[controller]/[action]")]
    public class AuthController(SignInManager<ApplicationUser> signInManager) : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            var target = Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
            return LocalRedirect($"/Account/Login?ReturnUrl={Uri.EscapeDataString(target!)}");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return LocalRedirect("/Account/Login");
        }
    }
}
