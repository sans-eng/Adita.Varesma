using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Payments;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Finance.Payments
{
    public interface IPaymentManager
    {
        #region Methods
        Task<Outcome<Guid, PaymentError>> SubmitAsync(
              Guid billId,
              Guid cashAccountId,
              decimal amount,
              PaymentMethod method,
              string? proofImagePath,
              CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PaymentError>> VerifyAsync(Guid paymentId, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PaymentError>> RejectAsync(Guid paymentId, string reason, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
