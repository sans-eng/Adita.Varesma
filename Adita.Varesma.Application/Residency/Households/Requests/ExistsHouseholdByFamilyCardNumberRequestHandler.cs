using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Households.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed class ExistsHouseholdByFamilyCardNumberRequestHandler(
    IHouseholdQueryService householdQueryService)
    : IRequestHandler<ExistsHouseholdByFamilyCardNumberRequest, Outcome<ExistsHouseholdByFamilyCardNumberResponse>>
{
    #region Private Fields

    private readonly IHouseholdQueryService _householdQueryService = householdQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<ExistsHouseholdByFamilyCardNumberResponse>> Handle(
        ExistsHouseholdByFamilyCardNumberRequest request,
        CancellationToken cancellationToken)
    {
        var exists = await _householdQueryService.ExistsByFamilyCardNumberAsync(
            request.FamilyCardNumber,
            request.ExcludeId,
            cancellationToken);

        return new ExistsHouseholdByFamilyCardNumberResponse(exists);
    }

    #endregion Public Methods
}