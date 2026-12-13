using Adita.Varesma.Application.Residency.Residents;
using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Households
{
    public sealed record HouseholdDetailDto(
     Guid Id,
     string HouseNumber,
     string FamilyCardNumber,
     OccupancyStatus OccupancyStatus,
     bool IsActive,
     IReadOnlyList<ResidentSummaryDto> Members);
}
