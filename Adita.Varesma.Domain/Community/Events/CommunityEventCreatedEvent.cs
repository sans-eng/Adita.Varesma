using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Community.Events
{
    public sealed record CommunityEventCreatedEvent(
        Guid CommunityEventId,
        string Title,
        string Location,
        DateTime StartAtUtc,
        DateTime? EndAtUtc,
        Guid CreatedByUserId) : DomainEvent;
}
