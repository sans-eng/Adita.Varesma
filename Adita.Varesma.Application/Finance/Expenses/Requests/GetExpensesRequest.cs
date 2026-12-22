using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Expenses.Responses;
using Adita.Varesma.Domain.Finance.Expenses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Expenses.Requests;

public sealed record GetExpensesRequest(
    ExpenseQueryFilter Filter) : IRequest<Outcome<GetExpensesResponse>>;