using Adita.Varesma.Application.Finance.Expenses.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Expenses.Commands;

public sealed class RecordExpenseCommandHandler(
    ExpenseManager expenseManager)
    : IRequestHandler<RecordExpenseCommand, RecordExpenseResponse>
{
    #region Private Fields

    private readonly ExpenseManager _expenseManager = expenseManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<RecordExpenseResponse> Handle(
        RecordExpenseCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _expenseManager.RecordAsync(
            request.CashAccountId,
            request.Category,
            request.Title,
            request.Amount,
            request.ExpenseDate,
            request.ReceiptImagePath,
            cancellationToken);

        return new RecordExpenseResponse(id);
    }

    #endregion Public Methods
}