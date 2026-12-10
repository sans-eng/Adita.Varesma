using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Finance.Bills;
using Adita.Varesma.Domain.Finance.Bills;

namespace Adita.Varesma.Application.Abstractions.Finance.Bills;

public interface IBillQueryService
{
    #region Methods

    Task<IReadOnlyList<RecurringBillDto>> GetAllRecurringBillsAsync(bool? isActive = null, CancellationToken cancellationToken = default);

    Task<PagedResult<BillListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        Guid? householdId = null,
        BillStatus? status = null,
        int? periodMonth = null,
        int? periodYear = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsForRecurringPeriodAsync(
        Guid householdId,
        Guid recurringBillId,
        int periodMonth,
        int periodYear,
        CancellationToken cancellationToken = default);

    Task<int> CountBillsInMonthAsync(int periodMonth, int periodYear, CancellationToken cancellationToken = default);

    #endregion Methods
}