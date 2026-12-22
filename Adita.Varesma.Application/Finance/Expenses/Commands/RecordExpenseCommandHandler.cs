using Adita.Varesma.Application.Abstractions.Finance.Expenses;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Finance.Expenses.Responses;
using Adita.Varesma.Domain.Finance.Expenses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Expenses.Commands;

public sealed class RecordExpenseCommandHandler(
    IExpenseManager expenseManager)
    : IRequestHandler<RecordExpenseCommand, Outcome<RecordExpenseResponse, ExpenseError>>
{
    #region Private Fields

    private readonly IExpenseManager _expenseManager = expenseManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<RecordExpenseResponse, ExpenseError>> Handle(
        RecordExpenseCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _expenseManager.RecordAsync(
            request.CashAccountId,
            request.Category,
            request.Title,
            request.Amount,
            request.ExpenseDate,
            request.ReceiptImagePath,
            cancellationToken);

        return result.Map(id => new RecordExpenseResponse(id));
    }

    #endregion Public Methods
}