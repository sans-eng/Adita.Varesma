using Adita.Varesma.Application.Abstractions.Pagination;

namespace Adita.Varesma.Application.Community.Events
{
    public sealed record CommunityEventQueryFilter(
        int Page = 1,
        int PageSize = 10,
        string? Title = null,
        string? Location = null,
        DateTime? StartAtUtc = null,
        DateTime? EndAtUtc = null,
        bool? IsCanceled = null,
        string? Search = null) : IPaginatedFilter;
}