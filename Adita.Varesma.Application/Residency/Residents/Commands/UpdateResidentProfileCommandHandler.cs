using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class UpdateResidentProfileCommandHandler(
    ResidentManager residentManager)
    : IRequestHandler<UpdateResidentProfileCommand>
{
    #region Private Fields

    private readonly ResidentManager _residentManager = residentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        UpdateResidentProfileCommand request,
        CancellationToken cancellationToken)
    {
        await _residentManager.UpdateProfileAsync(
            request.Id,
            request.FullName,
            request.NationalIdValue,
            cancellationToken);
    }

    #endregion Public Methods
}