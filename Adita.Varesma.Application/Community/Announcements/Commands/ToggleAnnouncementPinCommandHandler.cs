using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class ToggleAnnouncementPinCommandHandler(
    AnnouncementManager announcementManager) : IRequestHandler<ToggleAnnouncementPinCommand>
{
    #region Private Fields

    private readonly AnnouncementManager _announcementManager = announcementManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        ToggleAnnouncementPinCommand request,
        CancellationToken cancellationToken)
    {
        await _announcementManager.TogglePinAsync(
            request.Id,
            request.IsPinned,
            cancellationToken);
    }

    #endregion Public Methods
}