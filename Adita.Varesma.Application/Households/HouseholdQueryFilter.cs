using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Households;

public sealed record HouseholdQueryFilter(
    int Page = 1,
    int PageSize = 10,
    string? HouseNumber = null,
    string? FamilyCardNumber = null,
    OccupancyStatus? OccupancyStatus = null,
    bool? IsActive = null,
    string? Search = null);