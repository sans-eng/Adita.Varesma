using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Residency.ComiteeMembers;

public sealed class CommitteeMemberManager(
    IRepository<CommitteeMember> committeeMemberRepository,
    IRepository<Resident> residentRepository,
    IUnitOfWork unitOfWork)
{
    #region Private Fields

    private readonly IRepository<CommitteeMember> _committeeMemberRepository = committeeMemberRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Guid> CreateAsync(
        Guid residentId,
        string position,
        string period,
        CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.ResidentNotFound, DomainExceptionCodes.ResidentNotFound);

        if (resident.Status != ResidentStatus.Active)
            throw new DomainException(DomainErrorMessages.ResidentInactive, DomainExceptionCodes.ResidentInactive);

        if (string.IsNullOrWhiteSpace(position))
            throw new DomainException(DomainErrorMessages.CommitteePositionRequired, DomainExceptionCodes.CommitteePositionRequired);

        if (string.IsNullOrWhiteSpace(period))
            throw new DomainException(DomainErrorMessages.CommitteePeriodRequired, DomainExceptionCodes.CommitteePeriodRequired);

        var normalizedPosition = position.Trim();
        var normalizedPeriod = period.Trim();

        var alreadyAssigned = await _committeeMemberRepository.AnyAsync(
            x => x.ResidentId == residentId &&
                 x.Period == normalizedPeriod &&
                 x.IsActive,
            cancellationToken);

        if (alreadyAssigned)
            throw new DomainException(DomainErrorMessages.CommitteeMemberAlreadyAssigned, DomainExceptionCodes.CommitteeMemberAlreadyAssigned);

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

    public async Task UpdateAsync(
        Guid id,
        string position,
        string period,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(position))
            throw new DomainException(DomainErrorMessages.CommitteePositionRequired, DomainExceptionCodes.CommitteePositionRequired);

        if (string.IsNullOrWhiteSpace(period))
            throw new DomainException(DomainErrorMessages.CommitteePeriodRequired, DomainExceptionCodes.CommitteePeriodRequired);

        var member = await _committeeMemberRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.CommitteeMemberNotFound, DomainExceptionCodes.CommitteeMemberNotFound);

        member.Position = position.Trim();
        member.Period = period.Trim();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActiveStatusAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var member = await _committeeMemberRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.CommitteeMemberNotFound, DomainExceptionCodes.CommitteeMemberNotFound);

        member.IsActive = isActive;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}