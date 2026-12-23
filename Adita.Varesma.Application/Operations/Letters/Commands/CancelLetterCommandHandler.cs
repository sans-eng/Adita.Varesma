using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class CancelLetterCommandHandler(
    IAdministrativeLetterManager letterManager)
    : IRequestHandler<CancelLetterCommand, Outcome<Unit, LetterError>>
{
    #region Private Fields

    private readonly IAdministrativeLetterManager _letterManager = letterManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, LetterError>> Handle(
        CancelLetterCommand request,
        CancellationToken cancellationToken)
    {
        return await _letterManager.CancelAsync(
            request.LetterId,
            cancellationToken);
    }

    #endregion Public Methods
}