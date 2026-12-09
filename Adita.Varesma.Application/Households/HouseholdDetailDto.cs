using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Households
{
    public sealed record HouseholdDetailDto(
     Guid Id,
     string HouseNumber,
     string FamilyCardNumber,
     OccupancyStatus OccupancyStatus,
     bool IsActive,
     IReadOnlyList<ResidentSummaryDto> Members);
}
