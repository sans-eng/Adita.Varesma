using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class CreateCashAccountCommandHandler(
    CashAccountManager cashAccountManager)
    : IRequestHandler<CreateCashAccountCommand, CreateCashAccountResponse>
{
    #region Private Fields

    private readonly CashAccountManager _cashAccountManager = cashAccountManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreateCashAccountResponse> Handle(
        CreateCashAccountCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _cashAccountManager.CreateAsync(
            request.Name,
            request.InitialBalance,
            request.AccountNumber,
            cancellationToken);

        return new CreateCashAccountResponse(id);
    }

    #endregion Public Methods
}