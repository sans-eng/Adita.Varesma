using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Complaints
{
    public sealed record ComplaintRejectedEvent(
        Guid ComplaintId,
        Guid ResidentId,
        string Title,
        string Reason) : DomainEvent;
}
