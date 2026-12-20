using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed record DeleteAnnouncementCommand(Guid Id) : IRequest<Outcome<Unit, AnnouncementError>>;