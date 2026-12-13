namespace Adita.Varesma.Application.Residency.Households.Responses;

public sealed record GetActiveHouseholdIdsResponse(
    IReadOnlyList<Guid> HouseholdIds);