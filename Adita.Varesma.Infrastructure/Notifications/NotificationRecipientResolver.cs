using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Adita.Varesma.Infrastructure.Notifications;

public sealed class NotificationRecipientResolver(AppDbContext context) : INotificationRecipientResolver
{
    #region Public Methods

    public async Task<IReadOnlyList<Guid>> GetCommitteeUserIdsAsync(CancellationToken cancellationToken = default)
    {
        var identityIds = await context.CommitteeMembers
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Join(context.Residents.AsNoTracking(), c => c.ResidentId, r => r.Id, (_, r) => r.IdentityUserId)
            .ToListAsync(cancellationToken);

        return ParseDistinct(identityIds);
    }

    public async Task<IReadOnlyList<Guid>> GetUserIdsByResidentAsync(
        Guid residentId,
        CancellationToken cancellationToken = default) =>
        await GetUserIdsByResidentsAsync([residentId], cancellationToken);

    public async Task<IReadOnlyList<Guid>> GetUserIdsByResidentsAsync(
        IEnumerable<Guid> residentIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(residentIds);

        var ids = residentIds.Distinct().ToList();
        if (ids.Count == 0)
            return [];

        var identityIds = await context.Residents
            .AsNoTracking()
            .Where(r => ids.Contains(r.Id))
            .Select(r => r.IdentityUserId)
            .ToListAsync(cancellationToken);

        return ParseDistinct(identityIds);
    }

    public async Task<IReadOnlyList<Guid>> GetUserIdsByHouseholdAsync(
        Guid householdId,
        CancellationToken cancellationToken = default)
    {
        var identityIds = await context.Residents
            .AsNoTracking()
            .Where(r => r.HouseholdId == householdId && r.Status == ResidentStatus.Active)
            .Select(r => r.IdentityUserId)
            .ToListAsync(cancellationToken);

        return ParseDistinct(identityIds);
    }

    #endregion Public Methods

    #region Private Methods

    private static IReadOnlyList<Guid> ParseDistinct(IEnumerable<string?> identityIds) =>
        identityIds
            .Select(id => Guid.TryParse(id, out var guid) ? guid : Guid.Empty)
            .Where(guid => guid != Guid.Empty)
            .Distinct()
            .ToList();

    #endregion Private Methods
}
