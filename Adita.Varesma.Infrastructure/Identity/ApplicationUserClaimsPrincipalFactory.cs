using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Adita.Varesma.Infrastructure.Identity;

public sealed class ApplicationUserClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<ApplicationUser, ApplicationRole>(userManager, roleManager, options)
{
    #region Public Fields

    public const string ResidentIdClaim = "resident_id";

    #endregion Public Fields

    #region Protected Methods

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        if (user.ResidentId is { } residentId)
        {
            identity.AddClaim(new Claim(ResidentIdClaim, residentId.ToString()));
        }

        return identity;
    }

    #endregion Protected Methods
}
