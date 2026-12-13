using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Households
{
    public sealed record ResidentDetailDto(
      Guid Id,
      string FullName,
      string NationalId,
      FamilyRole Role,
      Guid? HouseholdId,
      string? HouseNumber,
      string? FamilyCardNumber);
}
