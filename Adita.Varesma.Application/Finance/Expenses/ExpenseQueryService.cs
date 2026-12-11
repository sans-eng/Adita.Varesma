using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.Expenses;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.Expenses;

namespace Adita.Varesma.Application.Finance.Expenses;

public class ExpenseQueryService(
    IRepository<Expense> expenseRepository,
    IRepository<CashAccount> cashAccountRepository) : IExpenseQueryService
{
    #region Private fields

    private readonly IRepository<Expense> _expenseRepository = expenseRepository;
    private readonly IRepository<CashAccount> _cashAccountRepository = cashAccountRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<ExpenseListItemDto>> GetPagedAsync(
        ExpenseQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Expense>();

        if (filter.CashAccountId.HasValue)
        {
            predicate = predicate.And(x => x.CashAccountId == filter.CashAccountId.Value);
        }

        if (filter.RecordedByUserId.HasValue)
        {
            predicate = predicate.And(x => x.RecordedByUserId == filter.RecordedByUserId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            var categoryTerm = filter.Category.Trim();
            predicate = predicate.And(x => x.Category.Contains(categoryTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            var titleTerm = filter.Title.Trim();
            predicate = predicate.And(x => x.Title.Contains(titleTerm));
        }

        if (filter.FromDate.HasValue)
        {
            predicate = predicate.And(x => x.ExpenseDate >= filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            predicate = predicate.And(x => x.ExpenseDate <= filter.ToDate.Value);
        }

        if (filter.MinAmount.HasValue)
        {
            predicate = predicate.And(x => x.Amount >= filter.MinAmount.Value);
        }

        if (filter.MaxAmount.HasValue)
        {
            predicate = predicate.And(x => x.Amount <= filter.MaxAmount.Value);
        }

        if (filter.HasReceipt.HasValue)
        {
            predicate = filter.HasReceipt.Value
                ? predicate.And(x => x.ReceiptImagePath != null)
                : predicate.And(x => x.ReceiptImagePath == null);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                x.Title.Contains(searchTerm) ||
                x.Category.Contains(searchTerm));
        }

        var pagedExpenses = await _expenseRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.CashAccountId,
                x.Category,
                x.Title,
                x.Amount,
                x.ExpenseDate,
                x.ReceiptImagePath
            },
            predicate: predicate,
            orderBy: q => q.OrderByDescending(x => x.ExpenseDate),
            cancellationToken: cancellationToken);

        var cashAccountIds = pagedExpenses.Items
            .Select(x => x.CashAccountId)
            .Distinct()
            .ToList();

        var accountNameMap = cashAccountIds.Count == 0
            ? []
            : (await _cashAccountRepository.GetPagedAsync(
                page: 1,
                pageSize: cashAccountIds.Count,
                selector: a => new { a.Id, a.Name },
                predicate: a => cashAccountIds.Contains(a.Id),
                cancellationToken: cancellationToken)).Items
                .ToDictionary(a => a.Id, a => a.Name);

        var items = pagedExpenses.Items
            .Select(x => new ExpenseListItemDto(
                x.Id,
                x.CashAccountId,
                accountNameMap.GetValueOrDefault(x.CashAccountId, "-"),
                x.Category,
                x.Title,
                x.Amount,
                x.ExpenseDate,
                x.ReceiptImagePath))
            .ToList();

        return new PagedResult<ExpenseListItemDto>(
            items,
            pagedExpenses.TotalCount,
            pagedExpenses.Page,
            pagedExpenses.PageSize);
    }

    #endregion Public methods
}