using Adita.Varesma.Application.Common.Results;
using Adita.Varesma.Application.Community.Announcements.Responses;
using Adita.Varesma.Application.Resources;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed class GetAnnouncementByIdRequestHandler(
    IAnnouncementQueryService announcementQueryService)
    : IRequestHandler<GetAnnouncementByIdRequest, Result<GetAnnouncementByIdResponse>>
{
    #region Private Fields

    private readonly IAnnouncementQueryService _announcementQueryService = announcementQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Result<GetAnnouncementByIdResponse>> Handle(
    GetAnnouncementByIdRequest request,
    CancellationToken cancellationToken)
    {
        var announcement = await _announcementQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        if (announcement is null)
        {
            return Error.NotFound(ErrorCodes.AnnouncementNotFound, ErrorMessages.Announcement_NotFound);
        }

        return Result.Success(new GetAnnouncementByIdResponse(announcement));
    }

    #endregion Public Methods
}