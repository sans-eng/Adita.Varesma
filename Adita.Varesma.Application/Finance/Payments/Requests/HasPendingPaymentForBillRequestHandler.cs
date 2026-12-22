using Adita.Varesma.Application.Abstractions.Finance.Payments;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Payments.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Requests;

public sealed class HasPendingPaymentForBillRequestHandler(
    IPaymentQueryService paymentQueryService)
    : IRequestHandler<HasPendingPaymentForBillRequest, Outcome<HasPendingPaymentForBillResponse>>
{
    #region Private Fields

    private readonly IPaymentQueryService _paymentQueryService = paymentQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<HasPendingPaymentForBillResponse>> Handle(
        HasPendingPaymentForBillRequest request,
        CancellationToken cancellationToken)
    {
        var hasPendingPayment = await _paymentQueryService.HasPendingPaymentForBillAsync(
            request.BillId,
            cancellationToken);

        return new HasPendingPaymentForBillResponse(hasPendingPayment);
    }

    #endregion Public Methods
}