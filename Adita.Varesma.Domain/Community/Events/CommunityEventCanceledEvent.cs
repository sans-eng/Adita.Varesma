using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Community.Events
{
    public sealed record CommunityEventCanceledEvent(
        Guid CommunityEventId,
        string Title,
        DateTime StartAtUtc) : DomainEvent;
}
