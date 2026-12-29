using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Community.Events
{
    public sealed record CommunityEventRescheduledEvent(
        Guid CommunityEventId,
        string Title,
        string PreviousLocation,
        DateTime PreviousStartAtUtc,
        string Location,
        DateTime StartAtUtc,
        DateTime? EndAtUtc) : DomainEvent;
}
