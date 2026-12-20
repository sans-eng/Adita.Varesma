using Adita.Varesma.Application.Abstractions.Community.Announcements;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class UpdateAnnouncementCommandHandler(
    IAnnouncementManager announcementManager) : IRequestHandler<UpdateAnnouncementCommand, Outcome<Unit, AnnouncementError>>
{
    #region Private Fields

    private readonly IAnnouncementManager _announcementManager = announcementManager;

    #endregion Private Fields

    #region Public Methods

    public Task<Outcome<Unit, AnnouncementError>> Handle(
        UpdateAnnouncementCommand request,
        CancellationToken cancellationToken)
    {
        return _announcementManager.UpdateAsync(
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