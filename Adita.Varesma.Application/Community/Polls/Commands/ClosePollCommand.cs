using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed record ClosePollCommand(Guid PollId) : IRequest;