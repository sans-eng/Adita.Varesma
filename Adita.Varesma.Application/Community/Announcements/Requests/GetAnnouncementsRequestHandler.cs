using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Announcements.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed class GetAnnouncementsRequestHandler(
    IAnnouncementQueryService announcementQueryService)
    : IRequestHandler<GetAnnouncementsRequest, Outcome<GetAnnouncementsResponse>>
{
    #region Private Fields

    private readonly IAnnouncementQueryService _announcementQueryService = announcementQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetAnnouncementsResponse>> Handle(
        GetAnnouncementsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _announcementQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetAnnouncementsResponse(result);
    }

    #endregion Public Methods
}