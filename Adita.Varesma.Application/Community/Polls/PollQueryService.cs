using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Community.Polls;

public class PollQueryService : IPollQueryService
{
    #region Private fields

    private readonly IPollRepository _pollRepository;

    #endregion Private fields

    #region Constructors

    public PollQueryService(IPollRepository pollRepository)
    {
        _pollRepository = pollRepository;
    }

    #endregion Constructors

    #region Public methods

    public async Task<PagedResult<PollListItemDto>> GetPagedAsync(
        PollQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Poll>();

        if (!string.IsNullOrWhiteSpace(filter.Question))
        {
            var questionTerm = filter.Question.Trim();
            predicate = predicate.And(x => x.Question.Contains(questionTerm));
        }

        if (filter.Status.HasValue)
        {
            predicate = predicate.And(x => x.Status == filter.Status.Value);
        }

        if (filter.ClosesFromUtc.HasValue)
        {
            predicate = predicate.And(x => x.ClosesAtUtc >= filter.ClosesFromUtc.Value);
        }

        if (filter.ClosesToUtc.HasValue)
        {
            predicate = predicate.And(x => x.ClosesAtUtc <= filter.ClosesToUtc.Value);
        }

        var pagedPolls = await _pollRepository.GetPagedWithVoteCountAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            predicate: predicate,
            minTotalVotes: filter.MinTotalVotes,
            maxTotalVotes: filter.MaxTotalVotes,
            cancellationToken: cancellationToken);

        var items = pagedPolls.Items
            .Select(x => new PollListItemDto(
                x.Poll.Id,
                x.Poll.Question,
                x.Poll.Status,
                x.Poll.ClosesAtUtc,
                x.TotalVotes))
            .ToList();

        return new PagedResult<PollListItemDto>(
            items,
            pagedPolls.TotalCount,
            pagedPolls.Page,
            pagedPolls.PageSize);
    }

    public async Task<PollDetailDto?> GetDetailByIdAsync(
        Guid id,
        Guid? currentResidentId = null,
        CancellationToken cancellationToken = default)
    {
        var poll = await _pollRepository.GetWithOptionsByIdAsync(id, cancellationToken);
        if (poll is null)
        {
            return default;
        }

        var votes = await _pollRepository.GetVotesByPollIdAsync(id, cancellationToken);
        var totalVoters = votes.Select(v => v.ResidentId).Distinct().Count();
        var totalVotes = votes.Count;

        var voteCountByOption = votes
            .GroupBy(v => v.PollOptionId)
            .ToDictionary(g => g.Key, g => g.Count());

        IReadOnlyList<Guid> currentResidentVotedOptionIds = currentResidentId.HasValue
            ? votes
                .Where(v => v.ResidentId == currentResidentId.Value)
                .Select(v => v.PollOptionId)
                .ToList()
            : [];

        var optionDtos = poll.Options
            .OrderBy(o => o.SortOrder)
            .Select(o =>
            {
                var voteCount = voteCountByOption.GetValueOrDefault(o.Id, 0);
                var percentage = totalVotes > 0
                    ? Math.Round((double)voteCount / totalVotes * 100, 2)
                    : 0d;

                return new PollOptionResultDto(
                    o.Id,
                    o.Label,
                    o.SortOrder,
                    voteCount,
                    percentage);
            })
            .ToList();

        return new PollDetailDto(
            poll.Id,
            poll.Question,
            poll.Description,
            poll.AllowMultipleChoices,
            poll.IsAnonymous,
            poll.Status,
            poll.ClosesAtUtc,
            totalVoters,
            optionDtos,
            currentResidentVotedOptionIds);
    }

    public async Task<bool> HasResidentVotedAsync(
        Guid pollId,
        Guid residentId,
        CancellationToken cancellationToken = default)
    {
        return await _pollRepository.HasResidentVotedAsync(pollId, residentId, cancellationToken);
    }

    #endregion Public methods
}