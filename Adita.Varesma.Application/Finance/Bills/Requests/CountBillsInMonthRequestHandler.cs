using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed class CountBillsInMonthRequestHandler(
    IBillQueryService billQueryService)
    : IRequestHandler<CountBillsInMonthRequest, CountBillsInMonthResponse>
{
    #region Private Fields

    private readonly IBillQueryService _billQueryService = billQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<CountBillsInMonthResponse> Handle(
        CountBillsInMonthRequest request,
        CancellationToken cancellationToken)
    {
        var count = await _billQueryService.CountBillsInMonthAsync(
            request.PeriodMonth,
            request.PeriodYear,
            cancellationToken);

        return new CountBillsInMonthResponse(count);
    }

    #endregion Public Methods
}