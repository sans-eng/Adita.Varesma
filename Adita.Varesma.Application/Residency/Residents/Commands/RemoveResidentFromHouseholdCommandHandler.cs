using Adita.Varesma.Application.Residency.Residents;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class RemoveResidentFromHouseholdCommandHandler(
    ResidentManager residentManager)
    : IRequestHandler<RemoveResidentFromHouseholdCommand>
{
    #region Private Fields

    private readonly ResidentManager _residentManager = residentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        RemoveResidentFromHouseholdCommand request,
        CancellationToken cancellationToken)
    {
        await _residentManager.RemoveFromHouseholdAsync(
            request.ResidentId,
            cancellationToken);
    }

    #endregion Public Methods
}