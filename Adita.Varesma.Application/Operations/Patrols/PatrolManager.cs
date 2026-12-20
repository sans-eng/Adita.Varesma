using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Operations.Patrols;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Operations.Patrols;

public sealed class PatrolManager(
    IPatrolScheduleRepository scheduleRepository,
    IRepository<Resident> residentRepository,
    IPatrolQueryService patrolQueryService,
    IUnitOfWork unitOfWork)
{
    #region Private Fields

    private readonly IPatrolScheduleRepository _scheduleRepository = scheduleRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IPatrolQueryService _patrolQueryService = patrolQueryService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Guid> CreateScheduleAsync(
        DateOnly patrolDate,
        string groupName,
        IReadOnlyList<Guid> residentIds,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        if (await _patrolQueryService.ExistsOnDateAsync(patrolDate, cancellationToken))
            throw new DomainException(string.Format(DomainErrorMessages.PatrolDuplicateDate, patrolDate), DomainExceptionCodes.PatrolDuplicateDate);

        var schedule = new PatrolSchedule(patrolDate, groupName, notes);

        foreach (var residentId in residentIds.Distinct())
        {
            _ = await _residentRepository.GetByIdAsync(residentId, cancellationToken)
                ?? throw new DomainException(DomainErrorMessages.ResidentNotFound, DomainExceptionCodes.ResidentNotFound);

            schedule.AssignMember(residentId);
        }

        _scheduleRepository.Add(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return schedule.Id;
    }

    public async Task AssignMemberAsync(Guid scheduleId, Guid residentId, CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.PatrolNotFound, DomainExceptionCodes.PatrolNotFound);

        _ = await _residentRepository.GetByIdAsync(residentId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.ResidentNotFound, DomainExceptionCodes.ResidentNotFound);

        schedule.AssignMember(residentId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveMemberAsync(Guid scheduleId, Guid residentId, CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.PatrolNotFound, DomainExceptionCodes.PatrolNotFound);

        schedule.RemoveMember(residentId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordAttendanceAsync(
        Guid scheduleId,
        Guid residentId,
        PatrolAttendanceStatus status,
        string? note = null,
        CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.PatrolNotFound, DomainExceptionCodes.PatrolNotFound);

        schedule.RecordAttendance(residentId, status, note);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CompleteScheduleAsync(
        Guid scheduleId,
        string? reportNotes = null,
        CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetByIdAsync(scheduleId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.PatrolNotFound, DomainExceptionCodes.PatrolNotFound);

        schedule.Complete(reportNotes);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}