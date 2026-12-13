using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class OpenPollCommandHandler(
    PollManager pollManager)
    : IRequestHandler<OpenPollCommand>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        OpenPollCommand request,
        CancellationToken cancellationToken)
    {
        await _pollManager.OpenAsync(
            request.PollId,
            cancellationToken);
    }

    #endregion Public Methods
}