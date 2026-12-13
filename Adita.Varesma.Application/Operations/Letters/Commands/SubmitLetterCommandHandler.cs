using Adita.Varesma.Application.Operations.Letters;
using Adita.Varesma.Application.Operations.Letters.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class SubmitLetterCommandHandler(
    AdministrativeLetterManager letterManager)
    : IRequestHandler<SubmitLetterCommand, SubmitLetterResponse>
{
    #region Private Fields

    private readonly AdministrativeLetterManager _letterManager = letterManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<SubmitLetterResponse> Handle(
        SubmitLetterCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _letterManager.SubmitAsync(
            request.ResidentId,
            request.Type,
            request.Purpose,
            request.Destination,
            request.AdditionalNotes,
            cancellationToken);

        return new SubmitLetterResponse(id);
    }

    #endregion Public Methods
}