using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Residents;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class AssignResidentToHouseholdCommandHandler(
    IResidentManager residentManager)
    : IRequestHandler<AssignResidentToHouseholdCommand, Outcome<Unit, ResidentError>>
{
    #region Private Fields

    private readonly IResidentManager _residentManager = residentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, ResidentError>> Handle(
        AssignResidentToHouseholdCommand request,
        CancellationToken cancellationToken)
    {
        return await _residentManager.AssignToHouseholdAsync(
            request.ResidentId,
            request.HouseholdId,
            request.Role,
            cancellationToken);
    }

    #endregion Public Methods
}