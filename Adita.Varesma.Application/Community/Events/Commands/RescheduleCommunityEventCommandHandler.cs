using Adita.Varesma.Application.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class RescheduleCommunityEventCommandHandler(
    CommunityEventManager communityEventManager)
    : IRequestHandler<RescheduleCommunityEventCommand>
{
    #region Private Fields

    private readonly CommunityEventManager _communityEventManager = communityEventManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        RescheduleCommunityEventCommand request,
        CancellationToken cancellationToken)
    {
        await _communityEventManager.RescheduleAsync(
            request.Id,
            request.Location,
            request.StartAtUtc,
            request.EndAtUtc,
            cancellationToken);
    }

    #endregion Public Methods
}