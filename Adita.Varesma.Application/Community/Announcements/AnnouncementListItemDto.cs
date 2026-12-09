using Adita.Varesma.Domain.Community.Announcements;

namespace Adita.Varesma.Application.Community.Announcements
{
    public sealed record AnnouncementListItemDto(
     Guid Id,
     string Title,
     AnnouncementCategory Category,
     bool IsPinned,
     string? AttachmentPath,
     DateTime PublishedAtUtc);
}
