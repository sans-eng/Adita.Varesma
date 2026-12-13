using Adita.Varesma.Application.Residency.Residents;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class AssignResidentToHouseholdCommandHandler(
    ResidentManager residentManager)
    : IRequestHandler<AssignResidentToHouseholdCommand>
{
    #region Private Fields

    private readonly ResidentManager _residentManager = residentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        AssignResidentToHouseholdCommand request,
        CancellationToken cancellationToken)
    {
        await _residentManager.AssignToHouseholdAsync(
            request.ResidentId,
            request.HouseholdId,
            request.Role,
            cancellationToken);
    }

    #endregion Public Methods
}