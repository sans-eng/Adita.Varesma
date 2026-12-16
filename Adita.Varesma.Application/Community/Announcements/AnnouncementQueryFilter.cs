using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Community.Announcements;

namespace Adita.Varesma.Application.Community.Announcements
{
    public sealed record AnnouncementQueryFilter(
        int Page = 1,
        int PageSize = 10,
        AnnouncementCategory? Category = null,
        string? Title = null,
        bool? IsPinned = null,
        DateTime? PublishedFromUtc = null,
        DateTime? PublishedToUtc = null,
        string? Search = null) : IPaginatedFilter;
}
