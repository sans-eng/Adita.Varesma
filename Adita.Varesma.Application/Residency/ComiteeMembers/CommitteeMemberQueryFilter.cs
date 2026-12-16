using Adita.Varesma.Application.Abstractions.Pagination;

namespace Adita.Varesma.Application.Residency.ComiteeMembers;

public sealed record CommitteeMemberQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? ResidentId = null,
    string? Position = null,
    string? Period = null,
    bool? IsActive = null,
    string? Search = null) : IPaginatedFilter;