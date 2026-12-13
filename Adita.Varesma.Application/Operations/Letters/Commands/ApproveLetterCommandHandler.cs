using Adita.Varesma.Application.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class ApproveLetterCommandHandler(
    AdministrativeLetterManager letterManager)
    : IRequestHandler<ApproveLetterCommand>
{
    #region Private Fields

    private readonly AdministrativeLetterManager _letterManager = letterManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        ApproveLetterCommand request,
        CancellationToken cancellationToken)
    {
        await _letterManager.ApproveAsync(
            request.LetterId,
            request.RtRwCode,
            request.CustomLetterNumber,
            request.ValidUntil,
            cancellationToken);
    }

    #endregion Public Methods
}