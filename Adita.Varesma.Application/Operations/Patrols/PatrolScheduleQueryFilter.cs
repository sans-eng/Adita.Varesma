using Adita.Varesma.Application.Abstractions.Pagination;

namespace Adita.Varesma.Application.Operations.Patrols;

public sealed record PatrolScheduleQueryFilter(
    int Page = 1,
    int PageSize = 10,
    DateOnly? FromDate = null,
    DateOnly? ToDate = null,
    bool? IsCompleted = null,
    Guid? ResidentId = null,
    string? GroupName = null,
    string? Search = null) : IPaginatedFilter;