using Adita.Varesma.Application.Abstractions.Community.Announcements;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Announcements.Responses;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class PublishAnnouncementCommandHandler(
    IAnnouncementManager announcementManager)
    : IRequestHandler<PublishAnnouncementCommand, Outcome<PublishAnnouncementResponse, AnnouncementError>>
{
    #region Private Fields

    private readonly IAnnouncementManager _announcementManager = announcementManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<PublishAnnouncementResponse, AnnouncementError>> Handle(
        PublishAnnouncementCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _announcementManager.PublishAsync(
            request.Title,
            request.Content,
            request.Category,
            request.IsPinned,
            request.AttachmentPath,
            cancellationToken);

        return result.Map(announcementId => new PublishAnnouncementResponse(announcementId));
    }

    #endregion Public Methods
}