using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Community.Announcements;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Community.Announcements;

public sealed class AnnouncementManager
{
    #region Private Fields

    private readonly IRepository<Announcement> _announcementRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public AnnouncementManager(
        IRepository<Announcement> announcementRepository,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _announcementRepository = announcementRepository;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> PublishAsync(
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

    public async Task UpdateAsync(
        Guid id,
        string title,
        string content,
        AnnouncementCategory category,
        bool isPinned,
        string? attachmentPath,
        CancellationToken cancellationToken = default)
    {
        var announcement = await _announcementRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.AnnouncementNotFound, DomainExceptionCodes.AnnouncementNotFound);

        announcement.Update(title, content, category, isPinned, attachmentPath);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task TogglePinAsync(Guid id, bool isPinned, CancellationToken cancellationToken = default)
    {
        var announcement = await _announcementRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.AnnouncementNotFound, DomainExceptionCodes.AnnouncementNotFound);

        announcement.TogglePin(isPinned);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var announcement = await _announcementRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.AnnouncementNotFound, DomainExceptionCodes.AnnouncementNotFound);

        _announcementRepository.Remove(announcement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}