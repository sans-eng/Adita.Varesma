using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.CashAccounts;

namespace Adita.Varesma.Application.Abstractions.Finance.CashAccounts;

public interface ICashAccountQueryService
{
    #region Methods

    Task<IReadOnlyList<CashAccountSummaryDto>> GetAllAsync(bool? isActive = null, CancellationToken cancellationToken = default);

    Task<PagedResult<CashBookEntryDto>> GetLedgerPagedAsync(
        int page,
        int pageSize,
        Guid? cashAccountId = null,
        TransactionType? type = null,
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        CancellationToken cancellationToken = default);

    #endregion Methods
}