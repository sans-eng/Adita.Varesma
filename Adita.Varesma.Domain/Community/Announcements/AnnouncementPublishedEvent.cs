using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Community.Announcements
{
    public sealed record AnnouncementPublishedEvent(
        Guid AnnouncementId,
        string Title,
        AnnouncementCategory Category,
        bool IsPinned,
        Guid PublishedByUserId) : DomainEvent;
}
