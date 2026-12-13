namespace Adita.Varesma.Application.Abstractions.Identity;

public interface IIdentityService
{
    #region Methods

    Task<UserAccountResult> CreateUserAsync(
        string userName,
        string email,
        string password,
        Guid? residentId = null,
        CancellationToken cancellationToken = default);

    Task<bool> LinkResidentAsync(
        Guid userId,
        Guid residentId,
        CancellationToken cancellationToken = default);

    Task<bool> AssignRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default);

    Task<bool> SetUserLockoutAsync(
        Guid userId,
        bool isLockedOut,
        CancellationToken cancellationToken = default);

    Task<UserAccountResult> ResetPasswordAsync(
        Guid userId,
        string newPassword,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetUserRolesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    #endregion Methods
}