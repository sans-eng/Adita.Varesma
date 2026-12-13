using Adita.Varesma.Application.Residency.Residents;
using Adita.Varesma.Application.Residency.Residents.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class CreateResidentCommandHandler(
    ResidentManager residentManager)
    : IRequestHandler<CreateResidentCommand, CreateResidentResponse>
{
    #region Private Fields

    private readonly ResidentManager _residentManager = residentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreateResidentResponse> Handle(
        CreateResidentCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _residentManager.CreateAsync(
            request.FullName,
            request.NationalIdValue,
            request.Role,
            request.HouseholdId,
            cancellationToken);

        return new CreateResidentResponse(id);
    }

    #endregion Public Methods
}