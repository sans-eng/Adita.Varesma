using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Households.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed class GetHouseholdDetailByIdRequestHandler(
    IHouseholdQueryService householdQueryService)
    : IRequestHandler<GetHouseholdDetailByIdRequest, Outcome<GetHouseholdDetailByIdResponse>>
{
    #region Private Fields

    private readonly IHouseholdQueryService _householdQueryService = householdQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetHouseholdDetailByIdResponse>> Handle(
        GetHouseholdDetailByIdRequest request,
        CancellationToken cancellationToken)
    {
        var household = await _householdQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        return new GetHouseholdDetailByIdResponse(household);
    }

    #endregion Public Methods
}