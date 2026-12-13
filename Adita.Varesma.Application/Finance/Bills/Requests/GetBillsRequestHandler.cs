using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed class GetBillsRequestHandler(
    IBillQueryService billQueryService)
    : IRequestHandler<GetBillsRequest, GetBillsResponse>
{
    #region Private Fields

    private readonly IBillQueryService _billQueryService = billQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<GetBillsResponse> Handle(
        GetBillsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _billQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetBillsResponse(result);
    }

    #endregion Public Methods
}