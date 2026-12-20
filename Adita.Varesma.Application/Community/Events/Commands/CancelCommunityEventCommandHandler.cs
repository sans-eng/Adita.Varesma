using Adita.Varesma.Application.Abstractions.Community.Events;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class CancelCommunityEventCommandHandler(
    ICommunityEventManager communityEventManager)
    : IRequestHandler<CancelCommunityEventCommand, Outcome<Unit, CommunityEventEventError>>
{
    #region Private Fields

    private readonly ICommunityEventManager _communityEventManager = communityEventManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, CommunityEventEventError>> Handle(
        CancelCommunityEventCommand request,
        CancellationToken cancellationToken)
    {
        return await _communityEventManager.CancelAsync(
            request.Id,
            cancellationToken);
    }

    #endregion Public Methods
}