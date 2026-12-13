using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Finance.Expenses;

namespace Adita.Varesma.Application.Finance.Expenses.Responses;

public sealed record GetExpensesResponse(
    PagedResult<ExpenseListItemDto> Result);