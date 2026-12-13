using Adita.Varesma.Application.Finance.Expenses;
using Adita.Varesma.Application.Finance.Expenses.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Expenses.Requests;

public sealed record GetExpensesRequest(
    ExpenseQueryFilter Filter) : IRequest<GetExpensesResponse>;