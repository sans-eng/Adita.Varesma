using Adita.Varesma.Application.Abstractions.Organization;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Organization.Responses;
using MediatR;

namespace Adita.Varesma.Application.Organization.Requests
{
    public sealed class GetNeighborhoodProfileRequestHandler(INeighborhoodProfileQueryService neighborhoodProfileQueryService) : IRequestHandler<GetNeighborhoodProfileRequest, Outcome<GetNeighborhoodProfileResponse>>
    {
        #region Private fields
        private readonly INeighborhoodProfileQueryService _neighborhoodProfileQueryService = neighborhoodProfileQueryService;
        #endregion Private fields

        #region Public methods
        public async Task<Outcome<GetNeighborhoodProfileResponse>> Handle(GetNeighborhoodProfileRequest request, CancellationToken cancellationToken)
        {
            var result = await _neighborhoodProfileQueryService.GetAsync(cancellationToken);
            return new GetNeighborhoodProfileResponse(result);
        }
        #endregion Public methods
    }
}
