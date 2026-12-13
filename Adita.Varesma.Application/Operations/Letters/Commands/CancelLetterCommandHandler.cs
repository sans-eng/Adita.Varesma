using Adita.Varesma.Application.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class CancelLetterCommandHandler(
    AdministrativeLetterManager letterManager)
    : IRequestHandler<CancelLetterCommand>
{
    #region Private Fields

    private readonly AdministrativeLetterManager _letterManager = letterManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        CancelLetterCommand request,
        CancellationToken cancellationToken)
    {
        await _letterManager.CancelAsync(
            request.LetterId,
            cancellationToken);
    }

    #endregion Public Methods
}