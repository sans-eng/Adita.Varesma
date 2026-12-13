using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Households
{
    public sealed record HouseholdListItemDto(
     Guid Id,
     string HouseNumber,
     string FamilyCardNumber,
     string? HeadOfHouseholdName,
     int MemberCount,
     OccupancyStatus OccupancyStatus,
     bool IsActive);
}
