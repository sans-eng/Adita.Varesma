using Adita.Varesma.Application.Abstractions.Finance.Payments;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Finance.Payments.Responses;
using Adita.Varesma.Domain.Finance.Payments;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class SubmitPaymentCommandHandler(
    IPaymentManager paymentManager)
    : IRequestHandler<SubmitPaymentCommand, Outcome<SubmitPaymentResponse, PaymentError>>
{
    #region Private Fields

    private readonly IPaymentManager _paymentManager = paymentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<SubmitPaymentResponse, PaymentError>> Handle(
        SubmitPaymentCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _paymentManager.SubmitAsync(
            request.BillId,
            request.CashAccountId,
            request.Amount,
            request.Method,
            request.ProofImagePath,
            cancellationToken);

        return result.Map(id => new SubmitPaymentResponse(id));
    }

    #endregion Public Methods
}