using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class ClosePollCommandHandler(
    PollManager pollManager)
    : IRequestHandler<ClosePollCommand>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        ClosePollCommand request,
        CancellationToken cancellationToken)
    {
        await _pollManager.CloseAsync(
            request.PollId,
            cancellationToken);
    }

    #endregion Public Methods
}