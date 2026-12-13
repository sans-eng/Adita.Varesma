using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class VerifyPaymentCommandHandler(
    PaymentManager paymentManager)
    : IRequestHandler<VerifyPaymentCommand>
{
    #region Private Fields

    private readonly PaymentManager _paymentManager = paymentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        VerifyPaymentCommand request,
        CancellationToken cancellationToken)
    {
        await _paymentManager.VerifyAsync(
            request.PaymentId,
            cancellationToken);
    }

    #endregion Public Methods
}