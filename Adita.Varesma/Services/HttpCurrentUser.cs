using System.Security.Claims;
using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Infrastructure.Identity;

namespace Adita.Varesma.Services;

public sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    #region Public Properties

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid UserId =>
        Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;

    public Guid? ResidentId =>
        Guid.TryParse(Principal?.FindFirstValue(ApplicationUserClaimsPrincipalFactory.ResidentIdClaim), out var id) ? id : null;

    #endregion Public Properties

    #region Private Properties

    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    #endregion Private Properties
}
