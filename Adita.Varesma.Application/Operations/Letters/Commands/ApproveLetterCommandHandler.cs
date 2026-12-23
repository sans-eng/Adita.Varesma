using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class ApproveLetterCommandHandler(
    IAdministrativeLetterManager letterManager)
    : IRequestHandler<ApproveLetterCommand, Outcome<Unit, LetterError>>
{
    #region Private Fields

    private readonly IAdministrativeLetterManager _letterManager = letterManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, LetterError>> Handle(
        ApproveLetterCommand request,
        CancellationToken cancellationToken)
    {
        return await _letterManager.ApproveAsync(
            request.LetterId,
            request.RtRwCode,
            request.CustomLetterNumber,
            request.ValidUntil,
            cancellationToken);
    }

    #endregion Public Methods
}