using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Residents
{
    public sealed record ResidentListItemDto(
     Guid Id,
     string FullName,
     string NationalId,
     FamilyRole Role,
     Guid? HouseholdId,
     string? HouseNumber,
     string? FamilyCardNumber);
}
