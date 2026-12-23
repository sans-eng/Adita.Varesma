using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Residents.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed class GetResidentDetailByIdRequestHandler(
    IResidentQueryService residentQueryService)
    : IRequestHandler<GetResidentDetailByIdRequest, Outcome<GetResidentDetailByIdResponse>>
{
    #region Private Fields

    private readonly IResidentQueryService _residentQueryService = residentQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetResidentDetailByIdResponse>> Handle(
        GetResidentDetailByIdRequest request,
        CancellationToken cancellationToken)
    {
        var resident = await _residentQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        return new GetResidentDetailByIdResponse(resident);
    }

    #endregion Public Methods
}