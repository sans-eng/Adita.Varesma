using Adita.Varesma.Application.Residency.ComiteeMembers;

namespace Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;

public interface ICommitteeMemberQueryService
{
    #region Methods

    Task<PagedResult<CommitteeMemberListItemDto>> GetPagedAsync(
        CommitteeMemberQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CommitteeMemberListItemDto>> GetActiveCommitteeAsync(
        string? period = null,
        CancellationToken cancellationToken = default);

    Task<CommitteeMemberListItemDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsInPeriodAsync(
        Guid residentId,
        string period,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    #endregion Methods
}