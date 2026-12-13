using Adita.Varesma.Application.Residency.Households;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class UpdateHouseholdCommandHandler(
    HouseholdManager householdManager)
    : IRequestHandler<UpdateHouseholdCommand>
{
    #region Private Fields

    private readonly HouseholdManager _householdManager = householdManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        UpdateHouseholdCommand request,
        CancellationToken cancellationToken)
    {
        await _householdManager.UpdateAsync(
            request.Id,
            request.HouseNumber,
            request.FamilyCardNumber,
            request.OccupancyStatus,
            cancellationToken);
    }

    #endregion Public Methods
}