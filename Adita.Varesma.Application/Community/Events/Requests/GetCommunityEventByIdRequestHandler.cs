using Adita.Varesma.Application.Abstractions.Community.Events;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Events.Responses;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Requests;

public sealed class GetCommunityEventByIdRequestHandler(
    ICommunityEventQueryService communityEventQueryService)
    : IRequestHandler<GetCommunityEventByIdRequest, Outcome<GetCommunityEventByIdResponse, CommunityEventEventError>>
{
    #region Private Fields

    private readonly ICommunityEventQueryService _communityEventQueryService = communityEventQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetCommunityEventByIdResponse, CommunityEventEventError>> Handle(
        GetCommunityEventByIdRequest request,
        CancellationToken cancellationToken)
    {
        var communityEvent = await _communityEventQueryService.GetByIdAsync(
            request.Id,
            cancellationToken);

        return new GetCommunityEventByIdResponse(communityEvent);
    }

    #endregion Public Methods
}