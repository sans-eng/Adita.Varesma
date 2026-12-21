using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Polls;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed record ClosePollCommand(Guid PollId) : IRequest<Outcome<Unit, PollError>>;