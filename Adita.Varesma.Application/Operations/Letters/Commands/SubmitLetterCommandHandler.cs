using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Operations.Letters;
using Adita.Varesma.Application.Operations.Letters.Responses;
using Adita.Varesma.Domain.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class SubmitLetterCommandHandler(
    IAdministrativeLetterManager letterManager)
    : IRequestHandler<SubmitLetterCommand, Outcome<SubmitLetterResponse, LetterError>>
{
    #region Private Fields

    private readonly IAdministrativeLetterManager _letterManager = letterManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<SubmitLetterResponse, LetterError>> Handle(
        SubmitLetterCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _letterManager.SubmitAsync(
            request.ResidentId,
            request.Type,
            request.Purpose,
            request.Destination,
            request.AdditionalNotes,
            cancellationToken);

        return result.Map(id => new SubmitLetterResponse(id));
    }

    #endregion Public Methods
}