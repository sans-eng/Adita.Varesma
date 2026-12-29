using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Complaints
{
    public sealed record ComplaintResolvedEvent(
        Guid ComplaintId,
        Guid ResidentId,
        string Title,
        string ResolutionNote) : DomainEvent;
}
