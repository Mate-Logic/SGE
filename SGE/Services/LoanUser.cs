using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using SGE.Shared;

namespace SGE.Services
{
    /// <summary>
    /// Quién está conectado y qué puede hacer con los préstamos. Lo usan LoanService y LoanDeskService
    /// para controlar los permisos también en el servidor (no solo ocultando botones).
    /// </summary>
    internal sealed record LoanUser(
        string? Id,
        string Name,
        bool IsProfessor,
        bool IsEmatp,
        bool ManagesNetbooks,
        int? DepotOrientationId,
        bool CanSeeAllLoans)
    {
        public static async Task<LoanUser> FromAsync(AuthenticationStateProvider provider)
        {
            var user = (await provider.GetAuthenticationStateAsync()).User;
            var name = $"{user.FindFirst(ClaimTypes.GivenName)?.Value} {user.FindFirst(ClaimTypes.Surname)?.Value}".Trim();
            var isEmatp = user.IsInRole(AppRoles.Ematp);
            return new LoanUser(
                user.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                name.Length > 0 ? name : user.Identity?.Name ?? "Sistema",
                user.IsInRole(AppRoles.Profesor),
                isEmatp,
                isEmatp && user.HasClaim(AppClaimTypes.ManagesComputers, "true"),
                AppClaimTypes.GetEmatpOrientationId(user),
                isEmatp || user.IsInRole(AppRoles.Directivo));
        }

        /// <summary>
        /// Préstamos de objetos: los gestiona el EMATP del depósito (orientación) de alguno de sus objetos.
        /// Los de uso general y el EMATP sin orientación no tienen restricción.
        /// </summary>
        public bool CanManageItems(IEnumerable<int?> itemOrientationIds) =>
            IsEmatp && (DepotOrientationId is null
                || !itemOrientationIds.Any()
                || itemOrientationIds.Any(o => o is null || o == DepotOrientationId));
    }
}
