using Adita.Varesma.Domain.Community.Announcements;

namespace Adita.Varesma.Application.Community.Announcements
{
    public sealed record AnnouncementDetailDto(
    Guid Id,
    string Title,
    string Content,
    AnnouncementCategory Category,
    bool IsPinned,
    string? AttachmentPath,
    Guid PublishedByUserId,
    DateTime PublishedAtUtc);
}
