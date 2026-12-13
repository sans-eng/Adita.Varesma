using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Households
{
    public sealed record ResidentSummaryDto(
     Guid Id,
     string FullName,
     FamilyRole Role,
     Gender Gender,
     ResidentStatus Status,
     string? PhoneNumber);
}
