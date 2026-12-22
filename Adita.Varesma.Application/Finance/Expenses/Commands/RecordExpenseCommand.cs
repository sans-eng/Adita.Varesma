using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Expenses.Responses;
using Adita.Varesma.Domain.Finance.Expenses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Expenses.Commands;

public sealed record RecordExpenseCommand(
    Guid CashAccountId,
    string Category,
    string Title,
    decimal Amount,
    DateOnly ExpenseDate,
    string? ReceiptImagePath = null) : IRequest<Outcome<RecordExpenseResponse, ExpenseError>>;