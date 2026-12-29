namespace Adita.Varesma.Application.Abstractions.Notifications;

public interface INotificationRecipientResolver
{
    #region Methods

    Task<IReadOnlyList<Guid>> GetCommitteeUserIdsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> GetUserIdsByResidentAsync(
        Guid residentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> GetUserIdsByResidentsAsync(
        IEnumerable<Guid> residentIds,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> GetUserIdsByHouseholdAsync(
        Guid householdId,
        CancellationToken cancellationToken = default);

    #endregion Methods
}
