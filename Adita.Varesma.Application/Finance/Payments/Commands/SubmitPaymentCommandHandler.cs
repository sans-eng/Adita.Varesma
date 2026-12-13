using Adita.Varesma.Application.Finance.Payments;
using Adita.Varesma.Application.Finance.Payments.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class SubmitPaymentCommandHandler(
    PaymentManager paymentManager)
    : IRequestHandler<SubmitPaymentCommand, SubmitPaymentResponse>
{
    #region Private Fields

    private readonly PaymentManager _paymentManager = paymentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<SubmitPaymentResponse> Handle(
        SubmitPaymentCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _paymentManager.SubmitAsync(
            request.BillId,
            request.CashAccountId,
            request.Amount,
            request.Method,
            request.ProofImagePath,
            cancellationToken);

        return new SubmitPaymentResponse(id);
    }

    #endregion Public Methods
}