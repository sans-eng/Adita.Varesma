using Adita.Varesma.Application.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class RejectLetterCommandHandler(
    AdministrativeLetterManager letterManager)
    : IRequestHandler<RejectLetterCommand>
{
    #region Private Fields

    private readonly AdministrativeLetterManager _letterManager = letterManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        RejectLetterCommand request,
        CancellationToken cancellationToken)
    {
        await _letterManager.RejectAsync(
            request.LetterId,
            request.Reason,
            cancellationToken);
    }

    #endregion Public Methods
}