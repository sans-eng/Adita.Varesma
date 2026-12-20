using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed record CancelCommunityEventCommand(Guid Id) : IRequest<Outcome<Unit, CommunityEventEventError>>;