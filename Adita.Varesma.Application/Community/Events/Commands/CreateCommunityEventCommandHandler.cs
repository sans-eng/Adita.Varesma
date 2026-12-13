using Adita.Varesma.Application.Community.Events;
using Adita.Varesma.Application.Community.Events.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class CreateCommunityEventCommandHandler(
    CommunityEventManager communityEventManager)
    : IRequestHandler<CreateCommunityEventCommand, CreateCommunityEventResponse>
{
    #region Private Fields

    private readonly CommunityEventManager _communityEventManager = communityEventManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreateCommunityEventResponse> Handle(
        CreateCommunityEventCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _communityEventManager.CreateAsync(
            request.Title,
            request.Description,
            request.Location,
            request.StartAtUtc,
            request.EndAtUtc,
            cancellationToken);

        return new CreateCommunityEventResponse(id);
    }

    #endregion Public Methods
}