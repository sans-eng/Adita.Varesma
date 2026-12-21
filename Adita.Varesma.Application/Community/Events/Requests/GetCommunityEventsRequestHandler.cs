using Adita.Varesma.Application.Abstractions.Community.Events;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Events.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Requests;

public sealed class GetCommunityEventsRequestHandler(
    ICommunityEventQueryService communityEventQueryService)
    : IRequestHandler<GetCommunityEventsRequest, Outcome<GetCommunityEventsResponse>>
{
    #region Private Fields

    private readonly ICommunityEventQueryService _communityEventQueryService = communityEventQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetCommunityEventsResponse>> Handle(
        GetCommunityEventsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _communityEventQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetCommunityEventsResponse(result);
    }

    #endregion Public Methods
}