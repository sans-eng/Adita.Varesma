using System.Linq.Expressions;
using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Abstractions.Community.Polls;

public interface IPollRepository : IRepository<Poll>
{
    #region Methods

    Task<Poll?> GetWithOptionsByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<(Poll Poll, int TotalVotes)>> GetPagedWithVoteCountAsync(
        int page,
        int pageSize,
        Expression<Func<Poll, bool>>? predicate = null,
        int? minTotalVotes = null,
        int? maxTotalVotes = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PollVote>> GetVotesByPollIdAsync(Guid pollId, CancellationToken cancellationToken = default);

    Task<bool> HasResidentVotedAsync(Guid pollId, Guid residentId, CancellationToken cancellationToken = default);

    #endregion Methods
}