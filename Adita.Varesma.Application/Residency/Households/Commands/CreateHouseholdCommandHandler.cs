using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Residency.Households.Responses;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class CreateHouseholdCommandHandler(
    IHouseholdManager householdManager)
    : IRequestHandler<CreateHouseholdCommand, Outcome<CreateHouseholdResponse, HouseholdError>>
{
    #region Private Fields

    private readonly IHouseholdManager _householdManager = householdManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreateHouseholdResponse, HouseholdError>> Handle(
        CreateHouseholdCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _householdManager.CreateAsync(
            request.HouseNumber,
            request.FamilyCardNumber,
            request.OccupancyStatus,
            cancellationToken);

        return result.Map(id => new CreateHouseholdResponse(id));
    }

    #endregion Public Methods
}