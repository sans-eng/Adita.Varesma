using Adita.Varesma.Application.Community.Polls;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class AddPollOptionCommandHandler(
    PollManager pollManager)
    : IRequestHandler<AddPollOptionCommand>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        AddPollOptionCommand request,
        CancellationToken cancellationToken)
    {
        await _pollManager.AddOptionAsync(
            request.PollId,
            request.Label,
            cancellationToken);
    }

    #endregion Public Methods
}