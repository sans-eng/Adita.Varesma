using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class RecordManualAdjustmentCommandHandler(
    ICashAccountManager cashAccountManager)
    : IRequestHandler<RecordManualAdjustmentCommand, Outcome<Unit, CashError>>
{
    #region Private Fields

    private readonly ICashAccountManager _cashAccountManager = cashAccountManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, CashError>> Handle(
        RecordManualAdjustmentCommand request,
        CancellationToken cancellationToken)
    {
        return await _cashAccountManager.RecordManualAdjustmentAsync(
             request.CashAccountId,
             request.Type,
             request.Amount,
             request.Description,
             request.ReferenceCode,
             cancellationToken);
    }

    #endregion Public Methods
}