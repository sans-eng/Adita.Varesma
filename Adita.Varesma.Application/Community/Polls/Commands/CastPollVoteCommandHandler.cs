using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Polls;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class CastPollVoteCommandHandler(
    PollManager pollManager)
    : IRequestHandler<CastPollVoteCommand, Outcome<Unit, PollError>>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, PollError>> Handle(
        CastPollVoteCommand request,
        CancellationToken cancellationToken)
    {
        return await _pollManager.CastVoteAsync(
            request.PollId,
            request.SelectedOptionIds,
            cancellationToken);
    }

    #endregion Public Methods
}