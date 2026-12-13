using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed record OpenPollCommand(Guid PollId) : IRequest;