using Adita.Varesma.Application.Abstractions.Community.Announcements;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class DeleteAnnouncementCommandHandler(
    IAnnouncementManager announcementManager)
    : IRequestHandler<DeleteAnnouncementCommand, Outcome<Unit, AnnouncementError>>
{
    #region Private Fields
    private readonly IAnnouncementManager _announcementManager = announcementManager;

    #endregion Private Fields

    #region Public Methods

    public Task<Outcome<Unit, AnnouncementError>> Handle(
        DeleteAnnouncementCommand request,
        CancellationToken cancellationToken)
    {
        return _announcementManager.DeleteAsync(
            request.Id,
            cancellationToken);
    }

    #endregion Public Methods
}