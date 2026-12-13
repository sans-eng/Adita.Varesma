using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Residents
{
    public sealed record ResidentSummaryDto(
     Guid Id,
     string FullName,
     FamilyRole Role,
     Gender Gender,
     ResidentStatus Status,
     string? PhoneNumber);
}
