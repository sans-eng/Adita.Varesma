using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Polls;
using Adita.Varesma.Domain.Community.Polls;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class AddPollOptionCommandHandler(
    PollManager pollManager)
    : IRequestHandler<AddPollOptionCommand, Outcome<Unit, PollError>>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, PollError>> Handle(
        AddPollOptionCommand request,
        CancellationToken cancellationToken)
    {
       var result = await _pollManager.AddOptionAsync(
            request.PollId,
            request.Label,
            cancellationToken);
        return result;
    }

    #endregion Public Methods
}