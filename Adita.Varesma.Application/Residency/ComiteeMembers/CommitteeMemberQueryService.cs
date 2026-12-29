using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.ComiteeMembers;

public class CommitteeMemberQueryService(
    IRepository<CommitteeMember> committeeMemberRepository,
    IRepository<Resident> residentRepository,
    IRepository<Household> householdRepository) : ICommitteeMemberQueryService
{
    #region Private fields

    private readonly IRepository<CommitteeMember> _committeeMemberRepository = committeeMemberRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<CommitteeMemberListItemDto>> GetPagedAsync(
        CommitteeMemberQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<CommitteeMember>();

        if (filter.ResidentId.HasValue)
        {
            predicate = predicate.And(x => x.ResidentId == filter.ResidentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Position))
        {
            var positionTerm = filter.Position.Trim();
            predicate = predicate.And(x => x.Position.Contains(positionTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Period))
        {
            var periodTerm = filter.Period.Trim();
            predicate = predicate.And(x => x.Period.Contains(periodTerm));
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(x => x.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                x.Position.Contains(searchTerm) ||
                x.Period.Contains(searchTerm));
        }

        var pagedMembers = await _committeeMemberRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new CommitteeMemberRow(
                x.Id,
                x.ResidentId,
                x.Position,
                x.Period,
                x.IsActive),
            predicate: predicate,
            orderBy: q => q
                .OrderByDescending(x => x.IsActive)
                .ThenByDescending(x => x.Period)
                .ThenBy(x => x.Position),
            cancellationToken: cancellationToken);

        var items = await MapToDtosAsync(pagedMembers.Items, cancellationToken);

        return new PagedResult<CommitteeMemberListItemDto>(
            items,
            pagedMembers.TotalCount,
            pagedMembers.Page,
            pagedMembers.PageSize);
    }

    public async Task<IReadOnlyList<CommitteeMemberListItemDto>> GetActiveCommitteeAsync(
        string? period = null,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<CommitteeMember>()
            .And(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(period))
        {
            var normalizedPeriod = period.Trim();
            predicate = predicate.And(x => x.Period == normalizedPeriod);
        }

        var result = await _committeeMemberRepository.GetPagedAsync(
            page: 1,
            pageSize: int.MaxValue,
            selector: x => new CommitteeMemberRow(
                x.Id,
                x.ResidentId,
                x.Position,
                x.Period,
                x.IsActive),
            predicate: predicate,
            orderBy: q => q.OrderBy(x => x.Position),
            cancellationToken: cancellationToken);

        return await MapToDtosAsync(result.Items, cancellationToken);
    }

    public async Task<CommitteeMemberListItemDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _committeeMemberRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: x => new CommitteeMemberRow(
                x.Id,
                x.ResidentId,
                x.Position,
                x.Period,
                x.IsActive),
            predicate: x => x.Id == id,
            cancellationToken: cancellationToken);

        if (result.Items.Count == 0)
        {
            return null;
        }

        var mapped = await MapToDtosAsync(result.Items, cancellationToken);
        return mapped.FirstOrDefault();
    }

    public async Task<bool> ExistsInPeriodAsync(
        Guid residentId,
        string period,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedPeriod = period.Trim();
        var predicate = PredicateBuilder.True<CommitteeMember>()
            .And(x => x.ResidentId == residentId && x.Period == normalizedPeriod);

        if (excludeId.HasValue)
        {
            predicate = predicate.And(x => x.Id != excludeId.Value);
        }

        return await _committeeMemberRepository.AnyAsync(predicate, cancellationToken);
    }

    #endregion Public methods

    #region Private methods

    private async Task<IReadOnlyList<CommitteeMemberListItemDto>> MapToDtosAsync(
        IReadOnlyList<CommitteeMemberRow> rows,
        CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var residentIds = rows
            .Select(x => x.ResidentId)
            .Distinct()
            .ToList();

        var residents = (await _residentRepository.GetPagedAsync(
            page: 1,
            pageSize: residentIds.Count,
            selector: r => new
            {
                r.Id,
                r.FullName,
                r.PhoneNumber,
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

        return rows
            .Select(x =>
            {
                residentMap.TryGetValue(x.ResidentId, out var resident);
                var houseNumber = resident?.HouseholdId is Guid householdId
                    ? houseNumberMap.GetValueOrDefault(householdId)
                    : null;

                return new CommitteeMemberListItemDto(
                    x.Id,
                    x.ResidentId,
                    resident?.FullName ?? "-",
                    resident?.PhoneNumber,
                    houseNumber,
                    x.Position,
                    x.Period,
                    x.IsActive);
            })
            .ToList();
    }

    private sealed record CommitteeMemberRow(
        Guid Id,
        Guid ResidentId,
        string Position,
        string Period,
        bool IsActive);

    #endregion Private methods
}