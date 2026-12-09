using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints
{
    public sealed record ComplaintListItemDto(
    Guid Id,
    string ResidentName,
    string HouseNumber,
    ComplaintCategory Category,
    string Title,
    ComplaintStatus Status,
    DateTime CreatedAtUtc);
}
