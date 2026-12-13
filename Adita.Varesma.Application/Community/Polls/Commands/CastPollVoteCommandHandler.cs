using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class CastPollVoteCommandHandler(
    PollManager pollManager)
    : IRequestHandler<CastPollVoteCommand>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        CastPollVoteCommand request,
        CancellationToken cancellationToken)
    {
        await _pollManager.CastVoteAsync(
            request.PollId,
            request.SelectedOptionIds,
            cancellationToken);
    }

    #endregion Public Methods
}