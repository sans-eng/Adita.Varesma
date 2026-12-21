using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Polls;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class ClosePollCommandHandler(
    PollManager pollManager)
    : IRequestHandler<ClosePollCommand, Outcome<Unit, PollError>>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, PollError>> Handle(
        ClosePollCommand request,
        CancellationToken cancellationToken)
    {
        return await _pollManager.CloseAsync(
            request.PollId,
            cancellationToken);
    }

    #endregion Public Methods
}