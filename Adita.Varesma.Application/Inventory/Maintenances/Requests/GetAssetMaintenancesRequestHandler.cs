using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Abstractions.Inventory.Maintenances;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Maintenances.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Maintenances.Requests
{
    public class GetAssetMaintenancesRequestHandler : IRequestHandler<GetAssetMaintenancesRequest, Outcome<GetAssetMaintenancesResponse>>
    {
        #region Private Fields
        private readonly IAssetMaintenanceQueryService _assetMaintenanceQueryService;
        #endregion Private Fields
        #region Constructors
        public GetAssetMaintenancesRequestHandler(IAssetMaintenanceQueryService assetMaintenanceQueryService)
        {
            _assetMaintenanceQueryService = assetMaintenanceQueryService;
        }
        #endregion Constructors
        #region Public Methods
        public async Task<Outcome<GetAssetMaintenancesResponse>> Handle(
            GetAssetMaintenancesRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _assetMaintenanceQueryService.GetPagedAsync(request.Filter, cancellationToken);
            return new GetAssetMaintenancesResponse(result);
        }
        #endregion Public Methods
    }
}
