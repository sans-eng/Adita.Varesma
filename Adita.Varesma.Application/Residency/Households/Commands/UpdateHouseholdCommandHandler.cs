using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class UpdateHouseholdCommandHandler(
    IHouseholdManager householdManager)
    : IRequestHandler<UpdateHouseholdCommand, Outcome<Unit, HouseholdError>>
{
    #region Private Fields

    private readonly IHouseholdManager _householdManager = householdManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, HouseholdError>> Handle(
        UpdateHouseholdCommand request,
        CancellationToken cancellationToken)
    {
        return await _householdManager.UpdateAsync(
            request.Id,
            request.HouseNumber,
            request.FamilyCardNumber,
            request.OccupancyStatus,
            cancellationToken);
    }

    #endregion Public Methods
}