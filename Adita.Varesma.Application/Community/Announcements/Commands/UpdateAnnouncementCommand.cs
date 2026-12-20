using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed record UpdateAnnouncementCommand(
    Guid Id,
    string Title,
    string Content,
    AnnouncementCategory Category,
    bool IsPinned,
    string? AttachmentPath = null) : IRequest<Outcome<Unit, AnnouncementError>>;