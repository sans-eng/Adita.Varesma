using Adita.Varesma.Application.Community.Announcements.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class PublishAnnouncementCommandHandler(
    AnnouncementManager announcementManager)
    : IRequestHandler<PublishAnnouncementCommand, PublishAnnouncementResponse>
{
    #region Private Fields

    private readonly AnnouncementManager _announcementManager = announcementManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<PublishAnnouncementResponse> Handle(
        PublishAnnouncementCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _announcementManager.PublishAsync(
            request.Title,
            request.Content,
            request.Category,
            request.IsPinned,
            request.AttachmentPath,
            cancellationToken);

        return new PublishAnnouncementResponse(id);
    }

    #endregion Public Methods
}