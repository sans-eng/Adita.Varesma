using Adita.Varesma.Application.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class CancelCommunityEventCommandHandler(
    CommunityEventManager communityEventManager)
    : IRequestHandler<CancelCommunityEventCommand>
{
    #region Private Fields

    private readonly CommunityEventManager _communityEventManager = communityEventManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        CancelCommunityEventCommand request,
        CancellationToken cancellationToken)
    {
        await _communityEventManager.CancelAsync(
            request.Id,
            cancellationToken);
    }

    #endregion Public Methods
}