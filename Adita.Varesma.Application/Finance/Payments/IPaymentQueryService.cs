using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Finance.Payments;

namespace Adita.Varesma.Application.Finance.Payments;

public interface IPaymentQueryService
{
    #region Methods

    Task<PagedResult<PaymentListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        PaymentStatus? status = null,
        Guid? householdId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasPendingPaymentForBillAsync(Guid billId, CancellationToken cancellationToken = default);

    #endregion Methods
}