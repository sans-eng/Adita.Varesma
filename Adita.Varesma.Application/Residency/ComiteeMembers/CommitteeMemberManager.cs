using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers;

public sealed class CommitteeMemberManager(
    IRepository<CommitteeMember> committeeMemberRepository,
    IRepository<Resident> residentRepository,
    IUnitOfWork unitOfWork) : ICommitteeMemberManager
{
    #region Private Fields

    private readonly IRepository<CommitteeMember> _committeeMemberRepository = committeeMemberRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, CommitteeError>> CreateAsync(
        Guid residentId,
        string position,
        string period,
        CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken);
        if (resident is null)
        {
            return new CommiteeInvalidResidentError(residentId);
        }

        if (resident.Status != ResidentStatus.Active)
        {
            return new CommitteeResidentInactiveError(residentId);
        }

        if (string.IsNullOrWhiteSpace(position))
        {
            return new CommitteePositionRequiredError();
        }

        if (string.IsNullOrWhiteSpace(period))
        {
            return new CommitteePeriodRequiredError();
        }

        var normalizedPosition = position.Trim();
        var normalizedPeriod = period.Trim();

        var alreadyAssigned = await _committeeMemberRepository.AnyAsync(
            x => x.ResidentId == residentId &&
                 x.Period == normalizedPeriod &&
                 x.IsActive,
            cancellationToken);

        if (alreadyAssigned)
        {
            return new CommitteeMemberAlreadyAssignedError(residentId);
        }

        var member = new CommitteeMember
        {
            ResidentId = residentId,
            Position = normalizedPosition,
            Period = normalizedPeriod,
            IsActive = true
        };

        _committeeMemberRepository.Add(member);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return member.Id;
    }

    public async Task<Outcome<Unit, CommitteeError>> UpdateAsync(
        Guid id,
        string position,
        string period,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(position))
        {
            return new CommitteePositionRequiredError();
        }

        if (string.IsNullOrWhiteSpace(period))
        {
            return new CommitteePeriodRequiredError();
        }

        var member = await _committeeMemberRepository.GetByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return new CommitteeMemberNotFoundError(id);
        }

        member.Position = position.Trim();
        member.Period = period.Trim();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, CommitteeError>> SetActiveStatusAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var member = await _committeeMemberRepository.GetByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return new CommitteeMemberNotFoundError(id);
        }

        member.IsActive = isActive;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}