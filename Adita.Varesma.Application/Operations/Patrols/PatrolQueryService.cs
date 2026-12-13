using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Operations.Patrols;

namespace Adita.Varesma.Application.Operations.Patrols;

public class PatrolQueryService(
    IPatrolScheduleRepository patrolScheduleRepository,
    IRepository<Resident> residentRepository,
    IRepository<Household> householdRepository) : IPatrolQueryService
{
    #region Private fields

    private readonly IPatrolScheduleRepository _patrolScheduleRepository = patrolScheduleRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<PatrolScheduleListItemDto>> GetPagedAsync(
        PatrolScheduleQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<PatrolSchedule>();

        if (filter.FromDate.HasValue)
        {
            predicate = predicate.And(x => x.PatrolDate >= filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            predicate = predicate.And(x => x.PatrolDate <= filter.ToDate.Value);
        }

        if (filter.IsCompleted.HasValue)
        {
            predicate = predicate.And(x => x.IsCompleted == filter.IsCompleted.Value);
        }

        if (filter.ResidentId.HasValue)
        {
            predicate = predicate.And(x =>
                x.Members.Any(m => m.ResidentId == filter.ResidentId.Value));
        }

        if (!string.IsNullOrWhiteSpace(filter.GroupName))
        {
            var groupTerm = filter.GroupName.Trim();
            predicate = predicate.And(x => x.GroupName.Contains(groupTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                x.GroupName.Contains(searchTerm) ||
                (x.Notes != null && x.Notes.Contains(searchTerm)));
        }

        return await _patrolScheduleRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new PatrolScheduleListItemDto(
                x.Id,
                x.PatrolDate,
                x.GroupName,
                x.Members.Count,
                x.Members.Count(m => m.AttendanceStatus == PatrolAttendanceStatus.Present),
                x.IsCompleted),
            predicate: predicate,
            orderBy: q => q.OrderByDescending(x => x.PatrolDate),
            cancellationToken: cancellationToken);
    }

    public async Task<PatrolScheduleDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var schedule = await _patrolScheduleRepository.GetWithMembersByIdAsync(id, cancellationToken);
        if (schedule is null)
        {
            return null;
        }

        var residentIds = schedule.Members
            .Select(m => m.ResidentId)
            .Distinct()
            .ToList();

        var residents = residentIds.Count == 0
            ? []
            : (await _residentRepository.GetPagedAsync(
                page: 1,
                pageSize: residentIds.Count,
                selector: r => new
                {
                    r.Id,
                    r.FullName,
                    r.HouseholdId
                },
                predicate: r => residentIds.Contains(r.Id),
                cancellationToken: cancellationToken)).Items;

        var residentMap = residents.ToDictionary(r => r.Id);

        var householdIds = residents
            .Where(r => r.HouseholdId.HasValue)
            .Select(r => r.HouseholdId!.Value)
            .Distinct()
            .ToList();

        var houseNumberMap = householdIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await _householdRepository.GetPagedAsync(
                page: 1,
                pageSize: householdIds.Count,
                selector: h => new { h.Id, h.HouseNumber },
                predicate: h => householdIds.Contains(h.Id),
                cancellationToken: cancellationToken)).Items
                .ToDictionary(h => h.Id, h => h.HouseNumber);

        var memberDtos = schedule.Members
            .Select(m =>
            {
                residentMap.TryGetValue(m.ResidentId, out var resident);
                var houseNumber = resident?.HouseholdId is Guid householdId
                    ? houseNumberMap.GetValueOrDefault(householdId, "-")
                    : "-";

                return new PatrolMemberDetailDto(
                    m.Id,
                    m.ResidentId,
                    resident?.FullName ?? "-",
                    houseNumber,
                    m.AttendanceStatus,
                    m.Note);
            })
            .OrderBy(m => m.HouseNumber)
            .ThenBy(m => m.ResidentName)
            .ToList();

        return new PatrolScheduleDetailDto(
            schedule.Id,
            schedule.PatrolDate,
            schedule.GroupName,
            schedule.Notes,
            schedule.IsCompleted,
            memberDtos);
    }

    public async Task<bool> ExistsOnDateAsync(
        DateOnly patrolDate,
        CancellationToken cancellationToken = default)
    {
        return await _patrolScheduleRepository.AnyAsync(
            x => x.PatrolDate == patrolDate,
            cancellationToken);
    }

    #endregion Public methods
}