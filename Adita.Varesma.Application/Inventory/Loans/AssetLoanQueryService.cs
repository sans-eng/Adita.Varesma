using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

public class AssetLoanQueryService(
    IAssetLoanRepository assetLoanRepository,
    IRepository<Resident> residentRepository,
    IRepository<Household> householdRepository,
    IRepository<Asset> assetRepository) : IAssetLoanQueryService
{
    #region Private fields
    private readonly IAssetLoanRepository _assetLoanRepository = assetLoanRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;
    private readonly IRepository<Asset> _assetRepository = assetRepository;

    #endregion Private fields

    #region Public methods
    public async Task<PagedResult<AssetLoanListItemDto>> GetPagedAsync(
        AssetLoanQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<AssetLoan>();

        if (filter.BorrowerResidentId.HasValue)
        {
            predicate = predicate.And(x => x.BorrowerResidentId == filter.BorrowerResidentId.Value);
        }

        if (filter.Status.HasValue)
        {
            predicate = predicate.And(x => x.Status == filter.Status.Value);
        }

        if (filter.BorrowDateFrom.HasValue)
        {
            predicate = predicate.And(x => x.BorrowDate >= filter.BorrowDateFrom.Value);
        }

        if (filter.BorrowDateTo.HasValue)
        {
            predicate = predicate.And(x => x.BorrowDate <= filter.BorrowDateTo.Value);
        }

        if (filter.ExpectedReturnDateFrom.HasValue)
        {
            predicate = predicate.And(x => x.ExpectedReturnDate >= filter.ExpectedReturnDateFrom.Value);
        }

        if (filter.ExpectedReturnDateTo.HasValue)
        {
            predicate = predicate.And(x => x.ExpectedReturnDate <= filter.ExpectedReturnDateTo.Value);
        }

        if (filter.IsOverdue.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            predicate = filter.IsOverdue.Value
                ? predicate.And(x => x.Status == LoanStatus.Borrowed && x.ExpectedReturnDate < today)
                : predicate.And(x => x.Status != LoanStatus.Borrowed || x.ExpectedReturnDate >= today);
        }

        if (!string.IsNullOrWhiteSpace(filter.LoanNumber))
        {
            var loanNumberTerm = filter.LoanNumber.Trim();
            predicate = predicate.And(x => x.LoanNumber.Contains(loanNumberTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Purpose))
        {
            var purposeTerm = filter.Purpose.Trim();
            predicate = predicate.And(x => x.Purpose.Contains(purposeTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                x.LoanNumber.Contains(searchTerm) ||
                x.Purpose.Contains(searchTerm));
        }

        var pagedLoans = await _assetLoanRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.LoanNumber,
                x.BorrowerResidentId,
                x.Purpose,
                x.BorrowDate,
                x.ExpectedReturnDate,
                x.Status,
                TotalItemTypes = x.Items.Count
            },
            predicate: predicate,
            orderBy: q => q
                .OrderByDescending(x => x.BorrowDate)
                .ThenByDescending(x => x.LoanNumber),
            cancellationToken: cancellationToken);

        var borrowerIds = pagedLoans.Items
            .Select(x => x.BorrowerResidentId)
            .Distinct()
            .ToList();

        var borrowers = borrowerIds.Count == 0
            ? []
            : (await _residentRepository.GetPagedAsync(
                page: 1,
                pageSize: borrowerIds.Count,
                selector: r => new
                {
                    r.Id,
                    r.FullName,
                    r.HouseholdId
                },
                predicate: r => borrowerIds.Contains(r.Id),
                cancellationToken: cancellationToken)).Items;

        var borrowerMap = borrowers.ToDictionary(r => r.Id);

        var householdIds = borrowers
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

        var items = pagedLoans.Items
            .Select(x =>
            {
                borrowerMap.TryGetValue(x.BorrowerResidentId, out var borrower);
                var houseNumber = borrower?.HouseholdId is Guid householdId
                    ? houseNumberMap.GetValueOrDefault(householdId, "-")
                    : "-";

                return new AssetLoanListItemDto(
                    x.Id,
                    x.LoanNumber,
                    borrower?.FullName ?? "-",
                    houseNumber,
                    x.Purpose,
                    x.BorrowDate,
                    x.ExpectedReturnDate,
                    x.Status,
                    x.TotalItemTypes);
            })
            .ToList();

        return new PagedResult<AssetLoanListItemDto>(
            items,
            pagedLoans.TotalCount,
            pagedLoans.Page,
            pagedLoans.PageSize);
    }

    public async Task<AssetLoanDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var loan = await _assetLoanRepository.GetWithItemsByIdAsync(id, cancellationToken);
        if (loan is null)
        {
            return null;
        }

        var borrowerResult = await _residentRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: r => new
            {
                r.FullName,
                r.HouseholdId
            },
            predicate: r => r.Id == loan.BorrowerResidentId,
            cancellationToken: cancellationToken);

        var borrower = borrowerResult.Items.FirstOrDefault();
        var houseNumber = "-";

        if (borrower?.HouseholdId is Guid householdId)
        {
            var householdResult = await _householdRepository.GetPagedAsync(
                page: 1,
                pageSize: 1,
                selector: h => h.HouseNumber,
                predicate: h => h.Id == householdId,
                cancellationToken: cancellationToken);

            houseNumber = householdResult.Items.FirstOrDefault() ?? "-";
        }

        var assetIds = loan.Items
            .Select(i => i.AssetId)
            .Distinct()
            .ToList();

        var assetMap = assetIds.Count == 0
            ? []
            : (await _assetRepository.GetPagedAsync(
                page: 1,
                pageSize: assetIds.Count,
                selector: a => new
                {
                    a.Id,
                    a.Code,
                    a.Name
                },
                predicate: a => assetIds.Contains(a.Id),
                cancellationToken: cancellationToken)).Items
                .ToDictionary(a => a.Id);

        var detailItems = loan.Items
            .Select(i =>
            {
                assetMap.TryGetValue(i.AssetId, out var asset);

                return new AssetLoanItemDetailDto(
                    i.Id,
                    i.AssetId,
                    asset?.Code ?? "-",
                    asset?.Name ?? "-",
                    i.RequestedQuantity,
                    i.ReturnedGoodQuantity,
                    i.ReturnedDamagedQuantity,
                    i.ReturnConditionNote);
            })
            .ToList();

        return new AssetLoanDetailDto(
            loan.Id,
            loan.LoanNumber,
            loan.BorrowerResidentId,
            borrower?.FullName ?? "-",
            houseNumber,
            loan.Purpose,
            loan.BorrowDate,
            loan.ExpectedReturnDate,
            loan.ActualReturnedAtUtc,
            loan.Status,
            loan.RejectionReason,
            detailItems);
    }

    public async Task<int> CountLoansInYearAsync(
        int year,
        CancellationToken cancellationToken = default)
    {
        return await _assetLoanRepository.CountAsync(
            x => x.BorrowDate.Year == year,
            cancellationToken);
    }

    #endregion Public methods
}