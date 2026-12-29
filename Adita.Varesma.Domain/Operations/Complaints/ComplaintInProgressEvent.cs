using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Complaints
{
    public sealed record ComplaintInProgressEvent(
        Guid ComplaintId,
        Guid ResidentId,
        string Title,
        string? Response) : DomainEvent;
}
