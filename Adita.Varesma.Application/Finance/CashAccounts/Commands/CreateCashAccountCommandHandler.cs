using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class CreateCashAccountCommandHandler(
    ICashAccountManager cashAccountManager)
    : IRequestHandler<CreateCashAccountCommand, Outcome<CreateCashAccountResponse, CashError>>
{
    #region Private Fields

    private readonly ICashAccountManager _cashAccountManager = cashAccountManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreateCashAccountResponse, CashError>> Handle(
        CreateCashAccountCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _cashAccountManager.CreateAsync(
            request.Name,
            request.InitialBalance,
            request.AccountNumber,
            cancellationToken);

        return result.Map(id => new CreateCashAccountResponse(id));
    }

    #endregion Public Methods
}