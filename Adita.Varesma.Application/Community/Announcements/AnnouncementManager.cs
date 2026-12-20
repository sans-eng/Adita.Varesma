using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Announcements;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements;

public sealed class AnnouncementManager(
    IRepository<Announcement> announcementRepository,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IAnnouncementManager
{
    #region Private Fields

    private readonly IRepository<Announcement> _announcementRepository = announcementRepository;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, AnnouncementError>> PublishAsync(
        string title,
        string content,
        AnnouncementCategory category,
        bool isPinned = false,
        string? attachmentPath = null,
        CancellationToken cancellationToken = default)
    {
        var announcement = new Announcement(
            title,
            content,
            category,
            _currentUser.UserId,
            isPinned,
            attachmentPath);

        _announcementRepository.Add(announcement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return announcement.Id;
    }

    public async Task<Outcome<Unit, AnnouncementError>> UpdateAsync(
        Guid id,
        string title,
        string content,
        AnnouncementCategory category,
        bool isPinned,
        string? attachmentPath,
        CancellationToken cancellationToken = default)
    {
        var announcement = await _announcementRepository.GetByIdAsync(id, cancellationToken);

        if (announcement is null)
        {
            return new AnnouncementNotFoundError(id);
        }

        announcement.Update(title, content, category, isPinned, attachmentPath);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async Task<Outcome<Unit, AnnouncementError>> TogglePinAsync(
        Guid id,
        bool isPinned,
        CancellationToken cancellationToken = default)
    {
        var announcement = await _announcementRepository.GetByIdAsync(id, cancellationToken);

        if (announcement is null)
        {
            return new AnnouncementNotFoundError(id);
        }

        announcement.TogglePin(isPinned);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async Task<Outcome<Unit, AnnouncementError>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var announcement = await _announcementRepository.GetByIdAsync(id, cancellationToken);

        if (announcement is null)
        {
            return new AnnouncementNotFoundError(id);
        }

        _announcementRepository.Remove(announcement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    #endregion Public Methods
}