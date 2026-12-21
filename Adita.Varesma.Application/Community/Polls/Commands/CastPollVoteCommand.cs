using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Polls;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed record CastPollVoteCommand(
    Guid PollId,
    IReadOnlyList<Guid> SelectedOptionIds) : IRequest<Outcome<Unit, PollError>>;