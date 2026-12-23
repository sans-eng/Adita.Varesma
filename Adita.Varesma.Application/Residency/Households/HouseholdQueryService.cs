using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Residents;
using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Households;

public class HouseholdQueryService(
    IRepository<Household> householdRepository,
    IRepository<Resident> residentRepository) : IHouseholdQueryService
{
    #region Private fields

    private readonly IRepository<Household> _householdRepository = householdRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<HouseholdListItemDto>> GetPagedAsync(
        HouseholdQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Household>();

        if (!string.IsNullOrWhiteSpace(filter.HouseNumber))
        {
            var houseTerm = filter.HouseNumber.Trim();
            predicate = predicate.And(x => x.HouseNumber.Contains(houseTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.FamilyCardNumber))
        {
            var kkTerm = filter.FamilyCardNumber.Trim();
            predicate = predicate.And(x => x.FamilyCardNumber.Contains(kkTerm));
        }

        if (filter.OccupancyStatus.HasValue)
        {
            predicate = predicate.And(x => x.OccupancyStatus == filter.OccupancyStatus.Value);
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(x => x.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                x.HouseNumber.Contains(searchTerm) ||
                x.FamilyCardNumber.Contains(searchTerm));
        }

        var pagedHouseholds = await _householdRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.HouseNumber,
                x.FamilyCardNumber,
                x.OccupancyStatus,
                x.IsActive
            },
            predicate: predicate,
            orderBy: q => q.OrderBy(x => x.HouseNumber),
            cancellationToken: cancellationToken);

        var householdIds = pagedHouseholds.Items
            .Select(x => x.Id)
            .ToList();

        var activeResidents = householdIds.Count == 0
            ? []
            : (await _residentRepository.GetPagedAsync(
                page: 1,
                pageSize: int.MaxValue,
                selector: r => new
                {
                    HouseholdId = r.HouseholdId!.Value,
                    r.FullName,
                    r.Role
                },
                predicate: r =>
                    r.HouseholdId.HasValue &&
                    householdIds.Contains(r.HouseholdId.Value) &&
                    r.Status == ResidentStatus.Active,
                cancellationToken: cancellationToken)).Items;

        var residentStatsMap = activeResidents
            .GroupBy(r => r.HouseholdId)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    HeadName = g.FirstOrDefault(r => r.Role == FamilyRole.Head)?.FullName,
                    Count = g.Count()
                });

        var items = pagedHouseholds.Items
            .Select(x =>
            {
                residentStatsMap.TryGetValue(x.Id, out var stats);

                return new HouseholdListItemDto(
                    x.Id,
                    x.HouseNumber,
                    x.FamilyCardNumber,
                    stats?.HeadName,
                    stats?.Count ?? 0,
                    x.OccupancyStatus,
                    x.IsActive);
            })
            .ToList();

        return new PagedResult<HouseholdListItemDto>(
            items,
            pagedHouseholds.TotalCount,
            pagedHouseholds.Page,
            pagedHouseholds.PageSize);
    }

    public async Task<HouseholdDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var householdResult = await _householdRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: x => new
            {
                x.Id,
                x.HouseNumber,
                x.FamilyCardNumber,
                x.OccupancyStatus,
                x.IsActive
            },
            predicate: x => x.Id == id,
            cancellationToken: cancellationToken);

        var household = householdResult.Items.FirstOrDefault();
        if (household is null)
        {
            return null;
        }

        var membersResult = await _residentRepository.GetPagedAsync(
            page: 1,
            pageSize: int.MaxValue,
            selector: r => new ResidentSummaryDto(
                r.Id,
                r.FullName,
                r.Role,
                r.Gender,
                r.Status,
                r.PhoneNumber),
            predicate: r => r.HouseholdId == id,
            orderBy: q => q
                .OrderBy(r => r.Role)
                .ThenBy(r => r.FullName),
            cancellationToken: cancellationToken);

        return new HouseholdDetailDto(
            household.Id,
            household.HouseNumber,
            household.FamilyCardNumber,
            household.OccupancyStatus,
            household.IsActive,
            membersResult.Items);
    }

    public async Task<bool> ExistsByHouseNumberAsync(
        string houseNumber,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = houseNumber.Trim();
        var predicate = PredicateBuilder.True<Household>()
            .And(x => x.HouseNumber == normalized);

        if (excludeId.HasValue)
        {
            predicate = predicate.And(x => x.Id != excludeId.Value);
        }

        return await _householdRepository.AnyAsync(predicate, cancellationToken);
    }

    public async Task<bool> ExistsByFamilyCardNumberAsync(
        string familyCardNumber,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = familyCardNumber.Trim();
        var predicate = PredicateBuilder.True<Household>()
            .And(x => x.FamilyCardNumber == normalized);

        if (excludeId.HasValue)
        {
            predicate = predicate.And(x => x.Id != excludeId.Value);
        }

        return await _householdRepository.AnyAsync(predicate, cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetActiveHouseholdIdsAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await _householdRepository.GetPagedAsync(
            page: 1,
            pageSize: int.MaxValue,
            selector: x => x.Id,
            predicate: x => x.IsActive,
            orderBy: q => q.OrderBy(x => x.HouseNumber),
            cancellationToken: cancellationToken);

        return result.Items;
    }

    #endregion Public methods
}