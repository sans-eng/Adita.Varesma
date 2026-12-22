using Adita.Varesma.Application.Abstractions.Finance.Payments;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Payments;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class VerifyPaymentCommandHandler(
    IPaymentManager paymentManager)
    : IRequestHandler<VerifyPaymentCommand, Outcome<Unit, PaymentError>>
{
    #region Private Fields

    private readonly IPaymentManager _paymentManager = paymentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, PaymentError>> Handle(
        VerifyPaymentCommand request,
        CancellationToken cancellationToken)
    {
       return await _paymentManager.VerifyAsync(
            request.PaymentId,
            cancellationToken);
    }

    #endregion Public Methods
}