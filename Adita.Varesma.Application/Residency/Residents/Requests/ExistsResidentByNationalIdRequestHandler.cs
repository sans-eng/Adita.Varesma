using Adita.Varesma.Application.Abstractions.Residency;
using Adita.Varesma.Application.Residency.Residents.Responses;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed class ExistsResidentByNationalIdRequestHandler(
    IResidentQueryService residentQueryService)
    : IRequestHandler<ExistsResidentByNationalIdRequest, ExistsResidentByNationalIdResponse>
{
    #region Private Fields

    private readonly IResidentQueryService _residentQueryService = residentQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<ExistsResidentByNationalIdResponse> Handle(
        ExistsResidentByNationalIdRequest request,
        CancellationToken cancellationToken)
    {
        var nik = new NationalId(request.NationalIdValue);

        var exists = await _residentQueryService.ExistsByNikAsync(
            nik,
            request.ExcludeId,
            cancellationToken);

        return new ExistsResidentByNationalIdResponse(exists);
    }

    #endregion Public Methods
}