using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Residency.Residents;
using Adita.Varesma.Application.Residency.Residents.Responses;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class CreateResidentCommandHandler(
    IResidentManager residentManager)
    : IRequestHandler<CreateResidentCommand, Outcome<CreateResidentResponse, ResidentError>>
{
    #region Private Fields

    private readonly IResidentManager _residentManager = residentManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreateResidentResponse, ResidentError>> Handle(
        CreateResidentCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _residentManager.CreateAsync(
            request.FullName,
            request.NationalIdValue,
            request.Role,
            request.HouseholdId,
            cancellationToken);

        return result.Map(id => new CreateResidentResponse(id));
    }

    #endregion Public Methods
}