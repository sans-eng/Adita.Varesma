using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed class GetAllRecurringBillsRequestHandler(
    IBillQueryService billQueryService)
    : IRequestHandler<GetAllRecurringBillsRequest, Outcome<GetAllRecurringBillsResponse>>
{
    #region Private Fields

    private readonly IBillQueryService _billQueryService = billQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetAllRecurringBillsResponse>> Handle(
        GetAllRecurringBillsRequest request,
        CancellationToken cancellationToken)
    {
        var recurringBills = await _billQueryService.GetAllRecurringBillsAsync(
            request.IsActive,
            cancellationToken);

        return new GetAllRecurringBillsResponse(recurringBills);
    }

    #endregion Public Methods
}