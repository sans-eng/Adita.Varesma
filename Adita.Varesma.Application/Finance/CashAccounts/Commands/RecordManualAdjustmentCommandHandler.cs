using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class RecordManualAdjustmentCommandHandler(
    CashAccountManager cashAccountManager)
    : IRequestHandler<RecordManualAdjustmentCommand>
{
    #region Private Fields

    private readonly CashAccountManager _cashAccountManager = cashAccountManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        RecordManualAdjustmentCommand request,
        CancellationToken cancellationToken)
    {
        await _cashAccountManager.RecordManualAdjustmentAsync(
            request.CashAccountId,
            request.Type,
            request.Amount,
            request.Description,
            request.ReferenceCode,
            cancellationToken);
    }

    #endregion Public Methods
}