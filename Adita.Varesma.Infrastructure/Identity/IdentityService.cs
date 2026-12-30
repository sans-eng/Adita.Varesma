using Adita.Varesma.Application.Abstractions.Identity;
using Adita.Varesma.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Adita.Varesma.Infrastructure.Identity;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    AppDbContext dbContext) : IIdentityService
{
    #region Public Methods

    public async Task<UserAccountResult> CreateUserAsync(
        string userName,
        string email,
        string password,
        Guid? residentId = null,
        CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser(userName) { Email = email, ResidentId = residentId };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return Failed(result);

        if (residentId is { } id)
        {
            await LinkResidentAsync(user.Id, id, cancellationToken);
        }

        return new UserAccountResult(true, user.Id);
    }

    public async Task<bool> LinkResidentAsync(Guid userId, Guid residentId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        var resident = await dbContext.Residents.FirstOrDefaultAsync(r => r.Id == residentId, cancellationToken);
        if (user is null || resident is null)
            return false;

        user.ResidentId = residentId;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return false;

        resident.IdentityUserId = userId.ToString();
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> AssignRoleAsync(Guid userId, string roleName, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null || !await roleManager.RoleExistsAsync(roleName))
            return false;

        if (await userManager.IsInRoleAsync(user, roleName))
            return true;

        return (await userManager.AddToRoleAsync(user, roleName)).Succeeded;
    }

    public async Task<bool> RemoveRoleAsync(Guid userId, string roleName, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return false;

        if (!await userManager.IsInRoleAsync(user, roleName))
            return true;

        return (await userManager.RemoveFromRoleAsync(user, roleName)).Succeeded;
    }

    public async Task<bool> SetUserLockoutAsync(Guid userId, bool isLockedOut, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return false;

        if (isLockedOut)
        {
            await userManager.SetLockoutEnabledAsync(user, true);
            return (await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue)).Succeeded;
        }

        var result = await userManager.SetLockoutEndDateAsync(user, null);
        if (result.Succeeded)
            await userManager.ResetAccessFailedCountAsync(user);

        return result.Succeeded;
    }

    public async Task<UserAccountResult> ResetPasswordAsync(Guid userId, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return new UserAccountResult(false, userId, ["User tidak ditemukan."]);

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, newPassword);
        return result.Succeeded ? new UserAccountResult(true, userId) : Failed(result, userId);
    }

    public async Task<IReadOnlyList<string>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return [];

        return [.. await userManager.GetRolesAsync(user)];
    }

    #endregion Public Methods

    #region Private Methods

    private static UserAccountResult Failed(IdentityResult result, Guid? userId = null) =>
        new(false, userId, [.. result.Errors.Select(e => e.Description)]);

    #endregion Private Methods
}
