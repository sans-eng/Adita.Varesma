using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class RemoveResidentFromHouseholdCommandHandler(
    IResidentManager residentManager)
    : IRequestHandler<RemoveResidentFromHouseholdCommand, Outcome<Unit, ResidentError>>
{
    #region Private Fields

    private readonly IResidentManager _residentManager = residentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, ResidentError>> Handle(
        RemoveResidentFromHouseholdCommand request,
        CancellationToken cancellationToken)
    {
        return await _residentManager.RemoveFromHouseholdAsync(
           request.ResidentId,
           cancellationToken);
    }

    #endregion Public Methods
}