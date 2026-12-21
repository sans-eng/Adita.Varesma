using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed class ExistsForRecurringPeriodRequestHandler(
    IBillQueryService billQueryService)
    : IRequestHandler<ExistsForRecurringPeriodRequest, Outcome<ExistsForRecurringPeriodResponse>>
{
    #region Private Fields

    private readonly IBillQueryService _billQueryService = billQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<ExistsForRecurringPeriodResponse>> Handle(
        ExistsForRecurringPeriodRequest request,
        CancellationToken cancellationToken)
    {
        var exists = await _billQueryService.ExistsForRecurringPeriodAsync(
            request.HouseholdId,
            request.RecurringBillId,
            request.PeriodMonth,
            request.PeriodYear,
            cancellationToken);

        return new ExistsForRecurringPeriodResponse(exists);
    }

    #endregion Public Methods
}