using Adita.Varesma.Application.Abstractions.Finance.Expenses;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Expenses.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Expenses.Requests;

public sealed class GetExpensesRequestHandler(
    IExpenseQueryService expenseQueryService)
    : IRequestHandler<GetExpensesRequest, Outcome<GetExpensesResponse>>
{
    #region Private Fields

    private readonly IExpenseQueryService _expenseQueryService = expenseQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetExpensesResponse>> Handle(
        GetExpensesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _expenseQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetExpensesResponse(result);
    }

    #endregion Public Methods
}