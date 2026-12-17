using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed class CountBillsInMonthRequestValidator : AbstractValidator<CountBillsInMonthRequest>
{
    #region Constructors

    public CountBillsInMonthRequestValidator()
    {
        RuleFor(x => x.PeriodMonth)
            .InclusiveBetween(1, 12).WithMessage(ValidationMessages.InvalidPeriodMonth);

        RuleFor(x => x.PeriodYear)
            .InclusiveBetween(2000, 2100).WithMessage(ValidationMessages.InvalidPeriodYear);
    }

    #endregion Constructors
}
