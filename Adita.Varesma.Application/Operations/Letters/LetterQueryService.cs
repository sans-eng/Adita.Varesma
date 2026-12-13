using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters;

public class LetterQueryService(
    IRepository<AdministrativeLetter> letterRepository,
    IRepository<Resident> residentRepository,
    IRepository<Household> householdRepository) : ILetterQueryService
{
    #region Private Fields

    private readonly IRepository<AdministrativeLetter> _letterRepository = letterRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;

    #endregion Private Fields

    #region Public Methods

    public async Task<PagedResult<LetterListItemDto>> GetPagedAsync(
        LetterQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<AdministrativeLetter>();

        if (filter.ResidentId.HasValue)
        {
            predicate = predicate.And(x => x.ResidentId == filter.ResidentId.Value);
        }

        if (filter.Status.HasValue)
        {
            predicate = predicate.And(x => x.Status == filter.Status.Value);
        }

        if (filter.Type.HasValue)
        {
            predicate = predicate.And(x => x.Type == filter.Type.Value);
        }

        if (filter.Classification.HasValue)
        {
            var typesInClassification = LetterCatalog
                .GetByClassification(filter.Classification.Value)
                .Select(t => t.Type)
                .ToList();

            predicate = predicate.And(x => typesInClassification.Contains(x.Type));
        }

        if (filter.RequestedFromUtc.HasValue)
        {
            predicate = predicate.And(x => x.RequestedAtUtc >= filter.RequestedFromUtc.Value);
        }

        if (filter.RequestedToUtc.HasValue)
        {
            predicate = predicate.And(x => x.RequestedAtUtc <= filter.RequestedToUtc.Value);
        }

        if (filter.ValidUntilFrom.HasValue)
        {
            predicate = predicate.And(x =>
                x.ValidUntil.HasValue && x.ValidUntil.Value >= filter.ValidUntilFrom.Value);
        }

        if (filter.ValidUntilTo.HasValue)
        {
            predicate = predicate.And(x =>
                x.ValidUntil.HasValue && x.ValidUntil.Value <= filter.ValidUntilTo.Value);
        }

        if (filter.IsExpired.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            predicate = filter.IsExpired.Value
                ? predicate.And(x =>
                    x.Status == LetterStatus.Approved &&
                    x.ValidUntil.HasValue &&
                    x.ValidUntil.Value < today)
                : predicate.And(x =>
                    x.Status != LetterStatus.Approved ||
                    !x.ValidUntil.HasValue ||
                    x.ValidUntil.Value >= today);
        }

        if (!string.IsNullOrWhiteSpace(filter.LetterNumber))
        {
            var numberTerm = filter.LetterNumber.Trim();
            predicate = predicate.And(x =>
                x.LetterNumber != null && x.LetterNumber.Contains(numberTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                (x.LetterNumber != null && x.LetterNumber.Contains(searchTerm)) ||
                x.Purpose.Contains(searchTerm) ||
                x.Destination.Contains(searchTerm));
        }

        var pagedLetters = await _letterRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.LetterNumber,
                x.Type,
                x.ResidentId,
                x.Purpose,
                x.Status,
                x.RequestedAtUtc,
                x.ValidUntil
            },
            predicate: predicate,
            orderBy: q => q.OrderByDescending(x => x.RequestedAtUtc),
            cancellationToken: cancellationToken);

        var residentIds = pagedLetters.Items
            .Select(x => x.ResidentId)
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

        var items = pagedLetters.Items
            .Select(x =>
            {
                residentMap.TryGetValue(x.ResidentId, out var resident);
                var houseNumber = resident?.HouseholdId is Guid householdId
                    ? houseNumberMap.GetValueOrDefault(householdId, "-")
                    : "-";

                var typeTitle = LetterCatalog.GetInfo(x.Type).Title;

                return new LetterListItemDto(
                    x.Id,
                    x.LetterNumber,
                    x.Type,
                    typeTitle,
                    resident?.FullName ?? "-",
                    houseNumber,
                    x.Purpose,
                    x.Status,
                    x.RequestedAtUtc,
                    x.ValidUntil);
            })
            .ToList();

        return new PagedResult<LetterListItemDto>(
            items,
            pagedLetters.TotalCount,
            pagedLetters.Page,
            pagedLetters.PageSize);
    }

    public async Task<LetterDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var letterResult = await _letterRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: x => new
            {
                x.Id,
                x.LetterNumber,
                x.Type,
                x.ResidentId,
                x.Purpose,
                x.Destination,
                x.AdditionalNotes,
                x.RenderedContent,
                x.Status,
                x.RejectionReason,
                x.RequestedAtUtc,
                x.ApprovedAtUtc,
                x.ValidUntil
            },
            predicate: x => x.Id == id,
            cancellationToken: cancellationToken);

        var letter = letterResult.Items.FirstOrDefault();
        if (letter is null)
        {
            return null;
        }

        var residentResult = await _residentRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: r => new
            {
                r.FullName,
                r.NationalId,
                r.HouseholdId
            },
            predicate: r => r.Id == letter.ResidentId,
            cancellationToken: cancellationToken);

        var resident = residentResult.Items.FirstOrDefault();
        var houseNumber = "-";

        if (resident?.HouseholdId is Guid householdId)
        {
            var householdResult = await _householdRepository.GetPagedAsync(
                page: 1,
                pageSize: 1,
                selector: h => h.HouseNumber,
                predicate: h => h.Id == householdId,
                cancellationToken: cancellationToken);

            houseNumber = householdResult.Items.FirstOrDefault() ?? "-";
        }

        var typeTitle = LetterCatalog.GetInfo(letter.Type).Title;

        return new LetterDetailDto(
            letter.Id,
            letter.LetterNumber,
            letter.Type,
            typeTitle,
            letter.ResidentId,
            resident?.FullName ?? "-",
            resident?.NationalId ?? "-",
            houseNumber,
            letter.Purpose,
            letter.Destination,
            letter.AdditionalNotes,
            letter.RenderedContent,
            letter.Status,
            letter.RejectionReason,
            letter.RequestedAtUtc,
            letter.ApprovedAtUtc,
            letter.ValidUntil);
    }

    public async Task<int> CountApprovedInYearAsync(
        string templateCode,
        int year,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(templateCode))
        {
            return 0;
        }

        var normalizedCode = templateCode.Trim();
        var matchingTypes = LetterCatalog.AllTypes
            .Where(t => string.Equals(t.TemplateCode, normalizedCode, StringComparison.OrdinalIgnoreCase))
            .Select(t => t.Type)
            .ToList();

        if (matchingTypes.Count == 0)
        {
            return 0;
        }

        var yearStartUtc = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var nextYearStartUtc = new DateTime(year + 1, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        return await _letterRepository.CountAsync(
            x => x.Status == LetterStatus.Approved &&
                 matchingTypes.Contains(x.Type) &&
                 x.ApprovedAtUtc.HasValue &&
                 x.ApprovedAtUtc.Value >= yearStartUtc &&
                 x.ApprovedAtUtc.Value < nextYearStartUtc,
            cancellationToken);
    }

    #endregion Public Methods
}