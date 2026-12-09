using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Households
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
