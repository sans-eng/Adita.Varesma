using Adita.Varesma.Application.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class UpdateAnnouncementCommandHandler(
    AnnouncementManager announcementManager) : IRequestHandler<UpdateAnnouncementCommand>
{
    #region Private Fields

    private readonly AnnouncementManager _announcementManager = announcementManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        UpdateAnnouncementCommand request,
        CancellationToken cancellationToken)
    {
        await _announcementManager.UpdateAsync(
            request.Id,
            request.Title,
            request.Content,
            request.Category,
            request.IsPinned,
            request.AttachmentPath,
            cancellationToken);
    }

    #endregion Public Methods
}