using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Operations.Patrols;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols;

public sealed class PatrolManager(
    IPatrolScheduleRepository scheduleRepository,
    IRepository<Resident> residentRepository,
    IPatrolQueryService patrolQueryService,
    IUnitOfWork unitOfWork) : IPatrolManager
{
    #region Private Fields

    private readonly IPatrolScheduleRepository _scheduleRepository = scheduleRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IPatrolQueryService _patrolQueryService = patrolQueryService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, PatrolError>> CreateScheduleAsync(
        DateOnly patrolDate,
        string groupName,
        IReadOnlyList<Guid> residentIds,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        if (await _patrolQueryService.ExistsOnDateAsync(patrolDate, cancellationToken))
        {
            return new PatrolDuplicateDateError(patrolDate);
        }

        var schedule = new PatrolSchedule(patrolDate, groupName, notes);

        foreach (var residentId in residentIds.Distinct())
        {
            var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken);
            if(resident == null)
            {
                return new PatrolMemberNotFoundError(residentId);
            }

            schedule.AssignMember(residentId);
        }

        _scheduleRepository.Add(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return schedule.Id;
    }

    public async Task<Outcome<Unit, PatrolError>> AssignMemberAsync(Guid scheduleId, Guid residentId, CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken);
        if(schedule == null)
        {
            return new PatrolNotFoundError(scheduleId);
        }

        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken);
        if(resident == null)
        {
            return new PatrolMemberNotFoundError(residentId);
        }

        schedule.AssignMember(residentId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async Task<Outcome<Unit, PatrolError>> RemoveMemberAsync(Guid scheduleId, Guid residentId, CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken);
        if (schedule == null)
        {
            return new PatrolNotFoundError(scheduleId);
        }

        schedule.RemoveMember(residentId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, PatrolError>> RecordAttendanceAsync(
        Guid scheduleId,
        Guid residentId,
        PatrolAttendanceStatus status,
        string? note = null,
        CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken);
        if (schedule == null)
        {
            return new PatrolNotFoundError(scheduleId);
        }

        schedule.RecordAttendance(residentId, status, note);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, PatrolError>> CompleteScheduleAsync(
        Guid scheduleId,
        string? reportNotes = null,
        CancellationToken cancellationToken = default)
    {
        var schedule = await _scheduleRepository.GetByIdAsync(scheduleId, cancellationToken);
        if (schedule == null)
        {
            return new PatrolNotFoundError(scheduleId);
        }

        schedule.Complete(reportNotes);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}