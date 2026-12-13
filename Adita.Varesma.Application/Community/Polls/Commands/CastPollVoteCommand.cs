using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed record CastPollVoteCommand(
    Guid PollId,
    IReadOnlyList<Guid> SelectedOptionIds) : IRequest;