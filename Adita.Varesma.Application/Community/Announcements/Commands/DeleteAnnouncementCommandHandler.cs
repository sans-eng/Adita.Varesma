using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class DeleteAnnouncementCommandHandler(
    AnnouncementManager announcementManager) : IRequestHandler<DeleteAnnouncementCommand>
{
    #region Private Fields

    private readonly AnnouncementManager _announcementManager = announcementManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        DeleteAnnouncementCommand request,
        CancellationToken cancellationToken)
    {
        await _announcementManager.DeleteAsync(
            request.Id,
            cancellationToken);
    }

    #endregion Public Methods
}