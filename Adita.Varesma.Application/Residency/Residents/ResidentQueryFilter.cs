using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Residents;

public sealed record ResidentQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? HouseholdId = null,
    FamilyRole? Role = null,
    Gender? Gender = null,
    ResidentStatus? Status = null,
    string? FullName = null,
    string? NationalId = null,
    string? Search = null) : IPaginatedFilter;