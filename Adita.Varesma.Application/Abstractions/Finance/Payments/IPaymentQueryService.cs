using Adita.Varesma.Application.Finance.Payments;

namespace Adita.Varesma.Application.Abstractions.Finance.Payments;

public interface IPaymentQueryService
{
    #region Methods

    Task<PagedResult<PaymentListItemDto>> GetPagedAsync(
        PaymentQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<bool> HasPendingPaymentForBillAsync(
        Guid billId,
        CancellationToken cancellationToken = default);

    #endregion Methods
}