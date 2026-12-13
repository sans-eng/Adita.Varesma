using Adita.Varesma.Application.Abstractions.Community.Announcements;
using Adita.Varesma.Application.Community.Announcements.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed class GetAnnouncementByIdRequestHandler(
    IAnnouncementQueryService announcementQueryService)
    : IRequestHandler<GetAnnouncementByIdRequest, GetAnnouncementByIdResponse>
{
    #region Private Fields

    private readonly IAnnouncementQueryService _announcementQueryService = announcementQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<GetAnnouncementByIdResponse> Handle(
        GetAnnouncementByIdRequest request,
        CancellationToken cancellationToken)
    {
        var announcement = await _announcementQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        return new GetAnnouncementByIdResponse(announcement);
    }

    #endregion Public Methods
}