using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Residency.Residents;

public class ResidentQueryService(
    IRepository<Resident> residentRepository,
    IRepository<Household> householdRepository) : IResidentQueryService
{
    #region Private fields

    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<ResidentListItemDto>> GetPagedAsync(
        ResidentQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Resident>();

        if (filter.HouseholdId.HasValue)
        {
            predicate = predicate.And(x => x.HouseholdId == filter.HouseholdId.Value);
        }

        if (filter.Role.HasValue)
        {
            predicate = predicate.And(x => x.Role == filter.Role.Value);
        }

        if (filter.Gender.HasValue)
        {
            predicate = predicate.And(x => x.Gender == filter.Gender.Value);
        }

        if (filter.Status.HasValue)
        {
            predicate = predicate.And(x => x.Status == filter.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            var nameTerm = filter.FullName.Trim();
            predicate = predicate.And(x => x.FullName.Contains(nameTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.NationalId))
        {
            var nikTerm = filter.NationalId.Trim();
            predicate = predicate.And(x =>
                x.NationalId != null && x.NationalId.Value.Contains(nikTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                x.FullName.Contains(searchTerm) ||
                (x.NationalId != null && x.NationalId.Value.Contains(searchTerm)));
        }

        var pagedResidents = await _residentRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.FullName,
                NationalId = x.NationalId != null ? x.NationalId.Value : string.Empty,
                x.Role,
                x.HouseholdId
            },
            predicate: predicate,
            orderBy: q => q.OrderBy(x => x.FullName),
            cancellationToken: cancellationToken);

        var householdIds = pagedResidents.Items
            .Where(x => x.HouseholdId.HasValue)
            .Select(x => x.HouseholdId!.Value)
            .Distinct()
            .ToList();

        var householdMap = householdIds.Count == 0
            ? []
            : (await _householdRepository.GetPagedAsync(
                page: 1,
                pageSize: householdIds.Count,
                selector: h => new
                {
                    h.Id,
                    h.HouseNumber,
                    h.FamilyCardNumber
                },
                predicate: h => householdIds.Contains(h.Id),
                cancellationToken: cancellationToken)).Items
                .ToDictionary(h => h.Id);

        var items = pagedResidents.Items
            .Select(x =>
            {
                var household = x.HouseholdId.HasValue
                    ? householdMap.GetValueOrDefault(x.HouseholdId.Value)
                    : null;

                return new ResidentListItemDto(
                    x.Id,
                    x.FullName,
                    x.NationalId,
                    x.Role,
                    x.HouseholdId,
                    household?.HouseNumber,
                    household?.FamilyCardNumber);
            })
            .ToList();

        return new PagedResult<ResidentListItemDto>(
            items,
            pagedResidents.TotalCount,
            pagedResidents.Page,
            pagedResidents.PageSize);
    }

    public async Task<ResidentDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var residentResult = await _residentRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: x => new
            {
                x.Id,
                x.FullName,
                NationalId = x.NationalId != null ? x.NationalId.Value : string.Empty,
                x.Role,
                x.HouseholdId,
                x.BirthPlace,
                x.BirthDate,
                x.Gender,
                x.Occupation,
                x.PhoneNumber,
                x.Email,
                x.Status
            },
            predicate: x => x.Id == id,
            cancellationToken: cancellationToken);

        var resident = residentResult.Items.FirstOrDefault();
        if (resident is null)
        {
            return null;
        }

        string? houseNumber = null;
        string? familyCardNumber = null;

        if (resident.HouseholdId.HasValue)
        {
            var householdResult = await _householdRepository.GetPagedAsync(
                page: 1,
                pageSize: 1,
                selector: h => new
                {
                    h.HouseNumber,
                    h.FamilyCardNumber
                },
                predicate: h => h.Id == resident.HouseholdId.Value,
                cancellationToken: cancellationToken);

            var household = householdResult.Items.FirstOrDefault();
            houseNumber = household?.HouseNumber;
            familyCardNumber = household?.FamilyCardNumber;
        }

        return new ResidentDetailDto(
            resident.Id,
            resident.FullName,
            resident.NationalId,
            resident.Role,
            resident.HouseholdId,
            houseNumber,
            familyCardNumber,
            resident.BirthPlace,
            resident.BirthDate,
            resident.Gender,
            resident.Occupation,
            resident.PhoneNumber,
            resident.Email,
            resident.Status);
    }

    public async Task<bool> ExistsByNikAsync(
        NationalId nationalId,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Resident>()
            .And(x => x.NationalId == nationalId);

        if (excludeId.HasValue)
        {
            predicate = predicate.And(x => x.Id != excludeId.Value);
        }

        return await _residentRepository.AnyAsync(predicate, cancellationToken);
    }

    public async Task<bool> HasHeadOfHouseholdAsync(
        Guid householdId,
        Guid? excludeResidentId = null,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Resident>()
            .And(x =>
                x.HouseholdId == householdId &&
                x.Role == FamilyRole.Head &&
                x.Status == ResidentStatus.Active);

        if (excludeResidentId.HasValue)
        {
            predicate = predicate.And(x => x.Id != excludeResidentId.Value);
        }

        return await _residentRepository.AnyAsync(predicate, cancellationToken);
    }

    #endregion Public methods
}