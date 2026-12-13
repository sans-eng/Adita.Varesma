using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Residents
{
    public sealed record ResidentDetailDto(
      Guid Id,
      string FullName,
      string NationalId,
      FamilyRole Role,
      Guid? HouseholdId,
      string? HouseNumber,
      string? FamilyCardNumber,
      string BirthPlace,
      DateOnly BirthDate,
      Gender Gender,
      string Occupation,
      string? PhoneNumber,
      string? Email,
      ResidentStatus Status);
}
