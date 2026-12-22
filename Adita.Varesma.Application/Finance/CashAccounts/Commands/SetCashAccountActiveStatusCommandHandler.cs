using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class SetCashAccountActiveStatusCommandHandler(
    ICashAccountManager cashAccountManager)
    : IRequestHandler<SetCashAccountActiveStatusCommand, Outcome<Unit, CashError>>
{
    #region Private Fields

    private readonly ICashAccountManager _cashAccountManager = cashAccountManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, CashError>> Handle(
        SetCashAccountActiveStatusCommand request,
        CancellationToken cancellationToken)
    {
        return await _cashAccountManager.SetActiveStatusAsync(
             request.Id,
             request.IsActive,
             cancellationToken);
    }

    #endregion Public Methods
}