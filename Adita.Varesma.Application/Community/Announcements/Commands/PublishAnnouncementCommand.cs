using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Announcements.Responses;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed record PublishAnnouncementCommand(
    string Title,
    string Content,
    AnnouncementCategory Category,
    bool IsPinned = false,
    string? AttachmentPath = null) : IRequest<Outcome<PublishAnnouncementResponse, AnnouncementError>>;