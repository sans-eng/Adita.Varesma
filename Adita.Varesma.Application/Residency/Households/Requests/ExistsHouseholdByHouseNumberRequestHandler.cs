using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Households.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Requests
{
    public sealed class ExistsHouseholdByHouseNumberRequestHandler(IHouseholdQueryService householdQueryService) : IRequestHandler<ExistsHouseholdByHouseNumberRequest, Outcome<ExistsHouseholdByHouseNumberResponse>>
    {
        #region Private Fields
        private readonly IHouseholdQueryService _householdQueryService = householdQueryService;

        #endregion Private Fields

        #region Public Methods

        public async Task<Outcome<ExistsHouseholdByHouseNumberResponse>> Handle(ExistsHouseholdByHouseNumberRequest request, CancellationToken cancellationToken)
        {
            var exists = await _householdQueryService.ExistsByHouseNumberAsync(request.HouseNumber, request.ExcludeId, cancellationToken);
            return new ExistsHouseholdByHouseNumberResponse(exists);
        }
        #endregion Public Methods
    }
}
