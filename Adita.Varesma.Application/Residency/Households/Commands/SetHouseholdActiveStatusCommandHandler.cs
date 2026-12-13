using Adita.Varesma.Application.Residency.Households;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class SetHouseholdActiveStatusCommandHandler(
    HouseholdManager householdManager)
    : IRequestHandler<SetHouseholdActiveStatusCommand>
{
    #region Private Fields

    private readonly HouseholdManager _householdManager = householdManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        SetHouseholdActiveStatusCommand request,
        CancellationToken cancellationToken)
    {
        await _householdManager.SetActiveStatusAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }

    #endregion Public Methods
}