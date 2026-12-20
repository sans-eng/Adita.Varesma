using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Common.Results;
using Adita.Varesma.Application.Community.Announcements.Responses;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed class GetAnnouncementByIdRequestHandler(
    IAnnouncementQueryService announcementQueryService)
    : IRequestHandler<GetAnnouncementByIdRequest, Outcome<GetAnnouncementByIdResponse, AnnouncementError>>
{
    #region Private Fields

    private readonly IAnnouncementQueryService _announcementQueryService = announcementQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetAnnouncementByIdResponse, AnnouncementError>> Handle(
    GetAnnouncementByIdRequest request,
    CancellationToken cancellationToken)
    {
        var announcement = await _announcementQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        if (announcement is null)
        {
            return new AnnouncementNotFoundError(request.Id);
        }

        return new GetAnnouncementByIdResponse(announcement);
    }

    #endregion Public Methods
}