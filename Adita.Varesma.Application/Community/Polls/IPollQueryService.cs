using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Community.Polls;

public interface IPollQueryService
{
    #region Methods

    Task<PagedResult<PollListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        PollStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<PollDetailDto?> GetDetailByIdAsync(Guid id, Guid? currentResidentId = null, CancellationToken cancellationToken = default);

    Task<bool> HasResidentVotedAsync(Guid pollId, Guid residentId, CancellationToken cancellationToken = default);

    #endregion Methods
}