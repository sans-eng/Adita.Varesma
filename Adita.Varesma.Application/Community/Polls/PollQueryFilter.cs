using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Community.Polls;

public sealed record PollQueryFilter(
    int Page = 1,
    int PageSize = 10,
    string? Question = null,
    PollStatus? Status = null,
    DateTime? ClosesFromUtc = null,
    DateTime? ClosesToUtc = null,
    int? MinTotalVotes = null,
    int? MaxTotalVotes = null) : IPaginatedFilter;