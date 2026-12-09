using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Community.Events;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Community.Events;

public sealed class CommunityEventManager
{
    #region Private Fields

    private readonly IRepository<CommunityEvent> _eventRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public CommunityEventManager(
        IRepository<CommunityEvent> eventRepository,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _eventRepository = eventRepository;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> CreateAsync(
        string title,
        string description,
        string location,
        DateTime startAtUtc,
        DateTime? endAtUtc,
        CancellationToken cancellationToken = default)
    {
        var communityEvent = new CommunityEvent(
            title,
            description,
            location,
            startAtUtc,
            endAtUtc,
            _currentUser.UserId);

        _eventRepository.Add(communityEvent);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return communityEvent.Id;
    }

    public async Task RescheduleAsync(
        Guid id,
        string location,
        DateTime startAtUtc,
        DateTime? endAtUtc,
        CancellationToken cancellationToken = default)
    {
        var communityEvent = await _eventRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.EventNotFound, DomainExceptionCodes.EventNotFound);

        communityEvent.Reschedule(location, startAtUtc, endAtUtc);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var communityEvent = await _eventRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.EventNotFound, DomainExceptionCodes.EventNotFound);

        communityEvent.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}