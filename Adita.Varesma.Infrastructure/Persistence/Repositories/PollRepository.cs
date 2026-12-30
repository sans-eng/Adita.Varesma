using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Domain.Community.Polls;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Adita.Varesma.Infrastructure.Persistence.Repositories;

public sealed class PollRepository(AppDbContext context) : EfRepository<Poll>(context), IPollRepository
{
    #region Public Methods

    public Task<Poll?> GetWithOptionsByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.Include(x => x.Options).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<PagedResult<(Poll Poll, int TotalVotes)>> GetPagedWithVoteCountAsync(
        int page,
        int pageSize,
        Expression<Func<Poll, bool>>? predicate = null,
        int? minTotalVotes = null,
        int? maxTotalVotes = null,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Max(pageSize, 1);

        IQueryable<Poll> polls = Set;
        if (predicate is not null)
            polls = polls.Where(predicate);

        var query = polls.Select(p => new
        {
            Poll = p,
            TotalVotes = Context.PollVotes.Count(v => v.PollId == p.Id)
        });

        if (minTotalVotes.HasValue)
            query = query.Where(x => x.TotalVotes >= minTotalVotes.Value);

        if (maxTotalVotes.HasValue)
            query = query.Where(x => x.TotalVotes <= maxTotalVotes.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(x => x.Poll.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<(Poll Poll, int TotalVotes)>(
            rows.Select(x => (x.Poll, x.TotalVotes)).ToList(),
            totalCount,
            page,
            pageSize);
    }

    public async Task<IReadOnlyList<PollVote>> GetVotesByPollIdAsync(Guid pollId, CancellationToken cancellationToken = default) =>
        await Context.PollVotes.Where(v => v.PollId == pollId).ToListAsync(cancellationToken);

    public Task<bool> HasResidentVotedAsync(Guid pollId, Guid residentId, CancellationToken cancellationToken = default) =>
        Context.PollVotes.AnyAsync(v => v.PollId == pollId && v.ResidentId == residentId, cancellationToken);

    #endregion Public Methods
}
