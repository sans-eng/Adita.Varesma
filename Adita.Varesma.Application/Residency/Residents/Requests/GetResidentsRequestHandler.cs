using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Residents.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed class GetResidentsRequestHandler(
    IResidentQueryService residentQueryService)
    : IRequestHandler<GetResidentsRequest, Outcome<GetResidentsResponse>>
{
    #region Private Fields

    private readonly IResidentQueryService _residentQueryService = residentQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetResidentsResponse>> Handle(
        GetResidentsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _residentQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetResidentsResponse(result);
    }

    #endregion Public Methods
}