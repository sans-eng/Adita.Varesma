using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Households;

public sealed record HouseholdQueryFilter(
    int Page = 1,
    int PageSize = 10,
    string? HouseNumber = null,
    string? FamilyCardNumber = null,
    OccupancyStatus? OccupancyStatus = null,
    bool? IsActive = null,
    string? Search = null) : IPaginatedFilter;