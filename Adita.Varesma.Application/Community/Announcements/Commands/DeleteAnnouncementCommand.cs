using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed record DeleteAnnouncementCommand(Guid Id) : IRequest;