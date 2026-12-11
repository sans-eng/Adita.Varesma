using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;

namespace Adita.Varesma.Application.Finance.CashAccounts;

public class CashAccountQueryService(
    IRepository<CashAccount> cashAccountRepository,
    IRepository<CashBookEntry> cashBookEntryRepository) : ICashAccountQueryService
{
    #region Private fields
    private readonly IRepository<CashAccount> _cashAccountRepository = cashAccountRepository;
    private readonly IRepository<CashBookEntry> _cashBookEntryRepository = cashBookEntryRepository;
    #endregion Private fields

    #region Public methods

    public async Task<IReadOnlyList<CashAccountSummaryDto>> GetAllAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<CashAccount>();

        if (isActive.HasValue)
        {
            predicate = predicate.And(x => x.IsActive == isActive.Value);
        }

        var result = await _cashAccountRepository.GetPagedAsync(
            page: 1,
            pageSize: int.MaxValue,
            selector: x => new CashAccountSummaryDto(
                x.Id,
                x.Name,
                x.AccountNumber,
                x.CurrentBalance,
                x.IsActive),
            predicate: predicate,
            orderBy: q => q.OrderBy(x => x.Name),
            cancellationToken: cancellationToken);

        return result.Items;
    }

    public async Task<PagedResult<CashBookEntryDto>> GetLedgerPagedAsync(
        CashBookEntryQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<CashBookEntry>();

        if (filter.CashAccountId.HasValue)
        {
            predicate = predicate.And(x => x.CashAccountId == filter.CashAccountId.Value);
        }

        if (filter.Type.HasValue)
        {
            predicate = predicate.And(x => x.Type == filter.Type.Value);
        }

        if (filter.FromUtc.HasValue)
        {
            predicate = predicate.And(x => x.TransactionDateUtc >= filter.FromUtc.Value);
        }

        if (filter.ToUtc.HasValue)
        {
            predicate = predicate.And(x => x.TransactionDateUtc <= filter.ToUtc.Value);
        }

        if (filter.MinAmount.HasValue)
        {
            predicate = predicate.And(x => x.Amount >= filter.MinAmount.Value);
        }

        if (filter.MaxAmount.HasValue)
        {
            predicate = predicate.And(x => x.Amount <= filter.MaxAmount.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.ReferenceCode))
        {
            var refTerm = filter.ReferenceCode.Trim();
            predicate = predicate.And(x =>
                x.ReferenceCode != null && x.ReferenceCode.Contains(refTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Description))
        {
            var descTerm = filter.Description.Trim();
            predicate = predicate.And(x => x.Description.Contains(descTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                x.Description.Contains(searchTerm) ||
                (x.ReferenceCode != null && x.ReferenceCode.Contains(searchTerm)));
        }

        var pagedEntries = await _cashBookEntryRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.CashAccountId,
                x.Type,
                x.Amount,
                x.BalanceAfter,
                x.Description,
                x.ReferenceCode,
                x.TransactionDateUtc
            },
            predicate: predicate,
            orderBy: q => q.OrderByDescending(x => x.TransactionDateUtc),
            cancellationToken: cancellationToken);

        var cashAccountIds = pagedEntries.Items
            .Select(x => x.CashAccountId)
            .Distinct()
            .ToList();

        var accountNameMap = cashAccountIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await _cashAccountRepository.GetPagedAsync(
                page: 1,
                pageSize: cashAccountIds.Count,
                selector: a => new { a.Id, a.Name },
                predicate: a => cashAccountIds.Contains(a.Id),
                cancellationToken: cancellationToken)).Items
                .ToDictionary(a => a.Id, a => a.Name);

        var items = pagedEntries.Items
            .Select(x => new CashBookEntryDto(
                x.Id,
                x.CashAccountId,
                accountNameMap.GetValueOrDefault(x.CashAccountId, "-"),
                x.Type,
                x.Amount,
                x.BalanceAfter,
                x.Description,
                x.ReferenceCode,
                x.TransactionDateUtc))
            .ToList();

        return new PagedResult<CashBookEntryDto>(
            items,
            pagedEntries.TotalCount,
            pagedEntries.Page,
            pagedEntries.PageSize);
    }

    #endregion Public methods
}