using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed record ToggleAnnouncementPinCommand(
    Guid Id,
    bool IsPinned) : IRequest;