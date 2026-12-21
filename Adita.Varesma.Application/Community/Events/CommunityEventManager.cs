using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Events;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Events.Responses;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events;

public sealed class CommunityEventManager(
    IRepository<CommunityEvent> eventRepository,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommunityEventManager
{
    #region Private Fields

    private readonly IRepository<CommunityEvent> _eventRepository = eventRepository;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, CommunityEventEventError>> CreateAsync(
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

    public async Task<Outcome<Unit, CommunityEventEventError>> RescheduleAsync(
        Guid id,
        string location,
        DateTime startAtUtc,
        DateTime? endAtUtc,
        CancellationToken cancellationToken = default)
    {
        var communityEvent = await _eventRepository.GetByIdAsync(id, cancellationToken);
        if (communityEvent == null)
        {
            return new CommunityEventEventNotFoundError(id);
        }

        communityEvent.Reschedule(location, startAtUtc, endAtUtc);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, CommunityEventEventError>> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var communityEvent = await _eventRepository.GetByIdAsync(id, cancellationToken);
        if (communityEvent == null)
        {
            return new CommunityEventEventNotFoundError(id);
        }

        communityEvent.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}