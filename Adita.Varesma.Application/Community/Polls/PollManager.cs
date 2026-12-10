using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Domain.Community.Polls;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Community.Polls;

public sealed class PollManager
{
    #region Private Fields

    private readonly IPollRepository _pollRepository;
    private readonly IRepository<PollVote> _voteRepository;
    private readonly IPollQueryService _pollQueryService;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public PollManager(
        IPollRepository pollRepository,
        IRepository<PollVote> voteRepository,
        IPollQueryService pollQueryService,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _pollRepository = pollRepository;
        _voteRepository = voteRepository;
        _pollQueryService = pollQueryService;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> CreateAsync(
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

    public async Task AddOptionAsync(Guid pollId, string label, CancellationToken cancellationToken = default)
    {
        var poll = await _pollRepository.GetWithOptionsByIdAsync(pollId, cancellationToken)
            ?? throw new DomainException(DomainMessages.PollNotFound, DomainExceptionCodes.PollNotFound);

        poll.AddOption(label);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task OpenAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var poll = await _pollRepository.GetWithOptionsByIdAsync(pollId, cancellationToken)
            ?? throw new DomainException(DomainMessages.PollNotFound, DomainExceptionCodes.PollNotFound);

        poll.Open();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CloseAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var poll = await _pollRepository.GetByIdAsync(pollId, cancellationToken)
            ?? throw new DomainException(DomainMessages.PollNotFound, DomainExceptionCodes.PollNotFound);

        poll.Close();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CastVoteAsync(
        Guid pollId,
        IReadOnlyList<Guid> selectedOptionIds,
        CancellationToken cancellationToken = default)
    {
        var residentId = _currentUser.ResidentId
            ?? throw new DomainException(DomainMessages.ComplaintNoResidentProfile, DomainExceptionCodes.PollNoResidentProfile);

        if (selectedOptionIds.Count == 0)
            throw new DomainException(DomainMessages.PollEmptySelection, DomainExceptionCodes.PollEmptySelection);

        var poll = await _pollRepository.GetWithOptionsByIdAsync(pollId, cancellationToken)
            ?? throw new DomainException(DomainMessages.PollNotFound, DomainExceptionCodes.PollNotFound);

        if (poll.Status != PollStatus.Open || DateTime.UtcNow > poll.ClosesAtUtc)
            throw new DomainException(DomainMessages.PollClosed, DomainExceptionCodes.PollClosed);

        if (!poll.AllowMultipleChoices && selectedOptionIds.Count > 1)
            throw new DomainException(DomainMessages.PollSingleChoiceOnly, DomainExceptionCodes.PollSingleChoiceOnly);

        if (await _pollQueryService.HasResidentVotedAsync(pollId, residentId, cancellationToken))
            throw new DomainException(DomainMessages.PollAlreadyVoted, DomainExceptionCodes.PollAlreadyVoted);

        var validOptionIds = poll.Options.Select(o => o.Id).ToHashSet();

        foreach (var optionId in selectedOptionIds.Distinct())
        {
            if (!validOptionIds.Contains(optionId))
                throw new DomainException(DomainMessages.PollInvalidOption, DomainExceptionCodes.PollInvalidOption);

            _voteRepository.Add(new PollVote(pollId, optionId, residentId));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}