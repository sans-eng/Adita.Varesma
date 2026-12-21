using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills.Responses;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed class CountBillsInMonthRequestHandler(
    IBillQueryService billQueryService)
    : IRequestHandler<CountBillsInMonthRequest, Outcome<CountBillsInMonthResponse>>
{
    #region Private Fields

    private readonly IBillQueryService _billQueryService = billQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CountBillsInMonthResponse>> Handle(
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