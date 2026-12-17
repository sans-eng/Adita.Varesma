using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Expenses.Requests;

public sealed class GetExpensesRequestValidator : AbstractValidator<GetExpensesRequest>
{
    #region Constructors

    public GetExpensesRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new ExpenseQueryFilterValidator());
    }

    #endregion Constructors
}
