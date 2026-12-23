using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class UpdateResidentProfileCommandHandler(
    IResidentManager residentManager)
    : IRequestHandler<UpdateResidentProfileCommand, Outcome<Unit, ResidentError>>
{
    #region Private Fields

    private readonly IResidentManager _residentManager = residentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, ResidentError>> Handle(
        UpdateResidentProfileCommand request,
        CancellationToken cancellationToken)
    {
        return await _residentManager.UpdateProfileAsync(
            request.Id,
            request.FullName,
            request.NationalIdValue,
            cancellationToken);
    }

    #endregion Public Methods
}