using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class RejectLetterCommandHandler(
    IAdministrativeLetterManager letterManager)
    : IRequestHandler<RejectLetterCommand, Outcome<Unit, LetterError>>
{
    #region Private Fields

    private readonly IAdministrativeLetterManager _letterManager = letterManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, LetterError>> Handle(
        RejectLetterCommand request,
        CancellationToken cancellationToken)
    {
        return await _letterManager.RejectAsync(
            request.LetterId,
            request.Reason,
            cancellationToken);
    }

    #endregion Public Methods
}