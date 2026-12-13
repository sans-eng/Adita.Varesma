using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Residency.Households.Responses;

public sealed record GetHouseholdsResponse(
    PagedResult<HouseholdListItemDto> Result);