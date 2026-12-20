using Adita.Varesma.Application.Abstractions.Community.Announcements;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class ToggleAnnouncementPinCommandHandler(
    IAnnouncementManager announcementManager) : IRequestHandler<ToggleAnnouncementPinCommand, Outcome<Unit, AnnouncementError>>
{
    #region Private Fields
    private readonly IAnnouncementManager _announcementManager = announcementManager;
    #endregion Private Fields

    #region Public Methods

    public Task<Outcome<Unit, AnnouncementError>> Handle(
        ToggleAnnouncementPinCommand request,
        CancellationToken cancellationToken)
    {
        return _announcementManager.TogglePinAsync(
            request.Id,
            request.IsPinned,
            cancellationToken);
    }

    #endregion Public Methods
}