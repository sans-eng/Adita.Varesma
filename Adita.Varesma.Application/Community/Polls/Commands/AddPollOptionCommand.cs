using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed record AddPollOptionCommand(
    Guid PollId,
    string Label) : IRequest;