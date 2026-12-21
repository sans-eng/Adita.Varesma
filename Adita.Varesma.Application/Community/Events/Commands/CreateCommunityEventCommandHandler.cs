using Adita.Varesma.Application.Abstractions.Community.Events;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Events.Responses;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class CreateCommunityEventCommandHandler(
    ICommunityEventManager communityEventManager)
    : IRequestHandler<CreateCommunityEventCommand, Outcome<CreateCommunityEventResponse, CommunityEventEventError>>
{
    #region Private Fields

    private readonly ICommunityEventManager _communityEventManager = communityEventManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreateCommunityEventResponse, CommunityEventEventError>> Handle(
        CreateCommunityEventCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _communityEventManager.CreateAsync(
            request.Title,
            request.Description,
            request.Location,
            request.StartAtUtc,
            request.EndAtUtc,
            cancellationToken);

        return result.Map(communityEvent => new CreateCommunityEventResponse(communityEvent));
    }

    #endregion Public Methods
}