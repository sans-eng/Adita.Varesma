using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Households;

namespace Adita.Varesma.Application.Abstractions.Households;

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