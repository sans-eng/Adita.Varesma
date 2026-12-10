using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Finance.Payments;
using Adita.Varesma.Domain.Finance.Payments;

namespace Adita.Varesma.Application.Abstractions.Finance.Payments;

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