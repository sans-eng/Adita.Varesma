using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Operations.Patrols;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Operations.Patrols;

public sealed class PatrolManager
{
    #region Private Fields

    private readonly IPatrolScheduleRepository _scheduleRepository;
    private readonly IRepository<Resident> _residentRepository;
    private readonly IPatrolQueryService _patrolQueryService;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public PatrolManager(
        IPatrolScheduleRepository scheduleRepository,
        IRepository<Resident> residentRepository,
        IPatrolQueryService patrolQueryService,
        IUnitOfWork unitOfWork)
    {
        _scheduleRepository = scheduleRepository;
        _residentRepository = residentRepository;
        _patrolQueryService = patrolQueryService;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> CreateScheduleAsync(
        DateOnly patrolDate,
        string groupName,
        IReadOnlyList<Guid> residentIds,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        if (await _patrolQueryService.ExistsOnDateAsync(patrolDate, cancellationToken))
            throw new DomainException(string.Format(DomainMessages.PatrolDuplicateDate, patrolDate), DomainExceptionCodes.PatrolDuplicateDate);

        var schedule = new PatrolSchedule(patrolDate, groupName, notes);

        foreach (var residentId in residentIds.Distinct())
        {
            _ = await _residentRepository.GetByIdAsync(residentId, cancellationToken)
                ?? throw new DomainException(DomainMessages.ResidentPatrolOfficerNotFound, DomainExceptionCodes.ResidentNotFound);

            schedule.AssignMember(residentId);
        }

        _scheduleRepository.Add(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return schedule.Id;
    }

    public async Task AssignMemberAsync(Guid scheduleId, Guid residentId, CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken)
            ?? throw new DomainException(DomainMessages.PatrolNotFound, DomainExceptionCodes.PatrolNotFound);

        _ = await _residentRepository.GetByIdAsync(residentId, cancellationToken)
            ?? throw new DomainException(DomainMessages.ResidentNotFound, DomainExceptionCodes.ResidentNotFound);

        schedule.AssignMember(residentId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveMemberAsync(Guid scheduleId, Guid residentId, CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken)
            ?? throw new DomainException(DomainMessages.PatrolNotFound, DomainExceptionCodes.PatrolNotFound);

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
            ?? throw new DomainException(DomainMessages.PatrolNotFound, DomainExceptionCodes.PatrolNotFound);

        schedule.RecordAttendance(residentId, status, note);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CompleteScheduleAsync(
        Guid scheduleId,
        string? reportNotes = null,
        CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetByIdAsync(scheduleId, cancellationToken)
            ?? throw new DomainException(DomainMessages.PatrolNotFound, DomainExceptionCodes.PatrolNotFound);

        schedule.Complete(reportNotes);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}