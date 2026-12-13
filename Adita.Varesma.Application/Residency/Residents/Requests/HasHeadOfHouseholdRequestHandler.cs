using Adita.Varesma.Application.Abstractions.Residency;
using Adita.Varesma.Application.Residency.Residents.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed class HasHeadOfHouseholdRequestHandler(
    IResidentQueryService residentQueryService)
    : IRequestHandler<HasHeadOfHouseholdRequest, HasHeadOfHouseholdResponse>
{
    #region Private Fields

    private readonly IResidentQueryService _residentQueryService = residentQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<HasHeadOfHouseholdResponse> Handle(
        HasHeadOfHouseholdRequest request,
        CancellationToken cancellationToken)
    {
        var hasHead = await _residentQueryService.HasHeadOfHouseholdAsync(
            request.HouseholdId,
            request.ExcludeResidentId,
            cancellationToken);

        return new HasHeadOfHouseholdResponse(hasHead);
    }

    #endregion Public Methods
}