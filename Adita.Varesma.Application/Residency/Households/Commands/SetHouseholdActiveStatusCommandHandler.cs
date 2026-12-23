using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class SetHouseholdActiveStatusCommandHandler(
    IHouseholdManager householdManager)
    : IRequestHandler<SetHouseholdActiveStatusCommand, Outcome<Unit, HouseholdError>>
{
    #region Private Fields

    private readonly IHouseholdManager _householdManager = householdManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, HouseholdError>> Handle(
        SetHouseholdActiveStatusCommand request,
        CancellationToken cancellationToken)
    {
        return await _householdManager.SetActiveStatusAsync(
             request.Id,
             request.IsActive,
             cancellationToken);
    }

    #endregion Public Methods
}