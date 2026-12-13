using Adita.Varesma.Application.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class UpdateCashAccountInfoCommandHandler(
    CashAccountManager cashAccountManager)
    : IRequestHandler<UpdateCashAccountInfoCommand>
{
    #region Private Fields

    private readonly CashAccountManager _cashAccountManager = cashAccountManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        UpdateCashAccountInfoCommand request,
        CancellationToken cancellationToken)
    {
        await _cashAccountManager.UpdateInfoAsync(
            request.Id,
            request.Name,
            request.AccountNumber,
            cancellationToken);
    }

    #endregion Public Methods
}