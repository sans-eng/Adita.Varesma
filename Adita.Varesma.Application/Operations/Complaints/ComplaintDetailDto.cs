using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints
{
    public sealed record ComplaintDetailDto(
     Guid Id,
     Guid ResidentId,
     string ResidentName,
     string HouseNumber,
     ComplaintCategory Category,
     string Title,
     string Description,
     string? LocationNote,
     string? PhotoPath,
     ComplaintStatus Status,
     string? AdminResponse,
     DateTime CreatedAtUtc,
     DateTime? ResolvedAtUtc);
}
