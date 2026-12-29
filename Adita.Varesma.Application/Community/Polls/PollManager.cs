using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Community.Polls;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls;

public sealed class PollManager(
    IPollRepository pollRepository,
    IRepository<PollVote> voteRepository,
    IPollQueryService pollQueryService,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IPollManager
{
    #region Private Fields

    private readonly IPollRepository _pollRepository = pollRepository;
    private readonly IRepository<PollVote> _voteRepository = voteRepository;
    private readonly IPollQueryService _pollQueryService = pollQueryService;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, PollError>> CreateAsync(
        string question,
        DateTime closesAtUtc,
        IReadOnlyList<string> optionLabels,
        bool allowMultipleChoices = false,
        bool isAnonymous = false,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var poll = new Poll(
            question,
            closesAtUtc,
            _currentUser.UserId,
            allowMultipleChoices,
            isAnonymous,
            description);

        foreach (var label in optionLabels)
            poll.AddOption(label);

        _pollRepository.Add(poll);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return poll.Id;
    }

    public async Task<Outcome<Unit, PollError>> AddOptionAsync(Guid pollId, string label, CancellationToken cancellationToken = default)
    {
        var poll = await _pollRepository.GetWithOptionsByIdAsync(pollId, cancellationToken);

        if (poll == null)
        {
            return new PollNotFoundError(pollId);
        }

        poll.AddOption(label);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async Task<Outcome<Unit, PollError>> OpenAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var poll = await _pollRepository.GetWithOptionsByIdAsync(pollId, cancellationToken);

        if (poll == null)
        {
            return new PollNotFoundError(pollId);
        }

        poll.Open();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, PollError>> CloseAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var poll = await _pollRepository.GetByIdAsync(pollId, cancellationToken);

        if (poll == null)
        {
            return new PollNotFoundError(pollId);
        }

        poll.Close();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async Task<Outcome<Unit, PollError>> CastVoteAsync(
        Guid pollId,
        IReadOnlyList<Guid> selectedOptionIds,
        CancellationToken cancellationToken = default)
    {
        var residentId = _currentUser.ResidentId
            ?? throw new DomainException(DomainErrorMessages.ComplaintNoResidentProfile, DomainExceptionCodes.PollNoResidentProfile);

        if(residentId == Guid.Empty)
           return new PollNoResidentProfileError();

        if(selectedOptionIds.Count == 0)
        {
            return new PollEmptySelectionError();
        }

        var poll = await _pollRepository.GetWithOptionsByIdAsync(pollId, cancellationToken);

        if(poll == null)
        {
            return new PollNotFoundError(pollId);
        }

        if (poll.Status != PollStatus.Open || DateTime.UtcNow > poll.ClosesAtUtc)
        {
            return new PollClosedError(pollId);
        }

        if (!poll.AllowMultipleChoices && selectedOptionIds.Count > 1)
        {
            return new PollSingleChoiceOnlyError();
        }

        if (await _pollQueryService.HasResidentVotedAsync(pollId, residentId, cancellationToken))
        {
            return new PollAlreadyVotedError(pollId);
        }

        var validOptionIds = poll.Options.Select(o => o.Id).ToHashSet();

        foreach (var optionId in selectedOptionIds.Distinct())
        {
            if (!validOptionIds.Contains(optionId))
            {
                return new PollInvalidOptionError(optionId);
            }

            _voteRepository.Add(new PollVote(pollId, optionId, residentId));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    #endregion Public Methods
}