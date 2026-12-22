using Adita.Varesma.Application.Abstractions.Finance.Payments;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Payments.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Requests;

public sealed class GetPaymentsRequestHandler(
    IPaymentQueryService paymentQueryService)
    : IRequestHandler<GetPaymentsRequest, Outcome<GetPaymentsResponse>>
{
    #region Private Fields

    private readonly IPaymentQueryService _paymentQueryService = paymentQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetPaymentsResponse>> Handle(
        GetPaymentsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _paymentQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetPaymentsResponse(result);
    }

    #endregion Public Methods
}