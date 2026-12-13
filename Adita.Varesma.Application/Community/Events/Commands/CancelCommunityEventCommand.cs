using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed record CancelCommunityEventCommand(Guid Id) : IRequest;