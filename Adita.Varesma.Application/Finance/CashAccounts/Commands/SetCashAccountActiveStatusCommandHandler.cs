using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class SetCashAccountActiveStatusCommandHandler(
    CashAccountManager cashAccountManager)
    : IRequestHandler<SetCashAccountActiveStatusCommand>
{
    #region Private Fields

    private readonly CashAccountManager _cashAccountManager = cashAccountManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        SetCashAccountActiveStatusCommand request,
        CancellationToken cancellationToken)
    {
        await _cashAccountManager.SetActiveStatusAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }

    #endregion Public Methods
}