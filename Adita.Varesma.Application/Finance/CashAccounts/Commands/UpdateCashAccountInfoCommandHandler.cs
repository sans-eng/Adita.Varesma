using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class UpdateCashAccountInfoCommandHandler(
    ICashAccountManager cashAccountManager)
    : IRequestHandler<UpdateCashAccountInfoCommand, Outcome<Unit, CashError>>
{
    #region Private Fields

    private readonly ICashAccountManager _cashAccountManager = cashAccountManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, CashError>> Handle(
        UpdateCashAccountInfoCommand request,
        CancellationToken cancellationToken)
    {
        return await _cashAccountManager.UpdateInfoAsync(
            request.Id,
            request.Name,
            request.AccountNumber,
            cancellationToken);
    }

    #endregion Public Methods
}