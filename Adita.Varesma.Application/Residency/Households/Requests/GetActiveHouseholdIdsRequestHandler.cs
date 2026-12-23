using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Households.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed class GetActiveHouseholdIdsRequestHandler(
    IHouseholdQueryService householdQueryService)
    : IRequestHandler<GetActiveHouseholdIdsRequest, Outcome<GetActiveHouseholdIdsResponse>>
{
    #region Private Fields

    private readonly IHouseholdQueryService _householdQueryService = householdQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetActiveHouseholdIdsResponse>> Handle(
        GetActiveHouseholdIdsRequest request,
        CancellationToken cancellationToken)
    {
        var householdIds = await _householdQueryService.GetActiveHouseholdIdsAsync(
            cancellationToken);

        return new GetActiveHouseholdIdsResponse(householdIds);
    }

    #endregion Public Methods
}