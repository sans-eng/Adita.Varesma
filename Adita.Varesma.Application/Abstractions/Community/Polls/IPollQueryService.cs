using Adita.Varesma.Application.Community.Polls;

namespace Adita.Varesma.Application.Abstractions.Community.Polls;

public interface IPollQueryService
{
    #region Methods

    Task<PagedResult<PollListItemDto>> GetPagedAsync(
        PollQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<PollDetailDto?> GetDetailByIdAsync(
        Guid id,
        Guid? currentResidentId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasResidentVotedAsync(
        Guid pollId,
        Guid residentId,
        CancellationToken cancellationToken = default);

    #endregion Methods
}