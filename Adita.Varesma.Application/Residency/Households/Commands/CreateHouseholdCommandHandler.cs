using Adita.Varesma.Application.Residency.Households;
using Adita.Varesma.Application.Residency.Households.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class CreateHouseholdCommandHandler(
    HouseholdManager householdManager)
    : IRequestHandler<CreateHouseholdCommand, CreateHouseholdResponse>
{
    #region Private Fields

    private readonly HouseholdManager _householdManager = householdManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreateHouseholdResponse> Handle(
        CreateHouseholdCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _householdManager.CreateAsync(
            request.HouseNumber,
            request.FamilyCardNumber,
            request.OccupancyStatus,
            cancellationToken);

        return new CreateHouseholdResponse(id);
    }

    #endregion Public Methods
}