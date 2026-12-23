using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Households.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed class GetHouseholdsRequestHandler(
    IHouseholdQueryService householdQueryService)
    : IRequestHandler<GetHouseholdsRequest, Outcome<GetHouseholdsResponse>>
{
    #region Private Fields

    private readonly IHouseholdQueryService _householdQueryService = householdQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetHouseholdsResponse>> Handle(
        GetHouseholdsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _householdQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetHouseholdsResponse(result);
    }

    #endregion Public Methods
}