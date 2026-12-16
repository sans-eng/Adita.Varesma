using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints;

public sealed record ComplaintQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? ResidentId = null,
    ComplaintCategory? Category = null,
    ComplaintStatus? Status = null,
    DateTime? CreatedFromUtc = null,
    DateTime? CreatedToUtc = null,
    bool? HasPhoto = null,
    string? Title = null,
    string? LocationNote = null,
    string? Search = null) : IPaginatedFilter;