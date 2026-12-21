using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Polls;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class OpenPollCommandHandler(
    PollManager pollManager)
    : IRequestHandler<OpenPollCommand, Outcome<Unit, PollError>>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, PollError>> Handle(
        OpenPollCommand request,
        CancellationToken cancellationToken)
    {
        return await _pollManager.OpenAsync(
            request.PollId,
            cancellationToken);
    }

    #endregion Public Methods
}