using Adita.Varesma.Application.Finance.CashAccounts;

namespace Adita.Varesma.Application.Abstractions.Finance.CashAccounts;

public interface ICashAccountQueryService
{
    #region Methods

    Task<IReadOnlyList<CashAccountSummaryDto>> GetAllAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<CashBookEntryDto>> GetLedgerPagedAsync(
        CashBookEntryQueryFilter filter,
        CancellationToken cancellationToken = default);

    #endregion Methods
}