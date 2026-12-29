using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Complaints
{
    public sealed record ComplaintSubmittedEvent(
        Guid ComplaintId,
        Guid ResidentId,
        ComplaintCategory Category,
        string Title) : DomainEvent;
}
