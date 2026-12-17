using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed class ExistsForRecurringPeriodRequestValidator : AbstractValidator<ExistsForRecurringPeriodRequest>
{
    #region Constructors

    public ExistsForRecurringPeriodRequestValidator()
    {
        RuleFor(x => x.HouseholdId)
            .NotEmpty().WithMessage(ValidationMessages.HouseholdIdIsRequired);

        RuleFor(x => x.RecurringBillId)
            .NotEmpty().WithMessage(ValidationMessages.RecurringBillIdIsRequired);

        RuleFor(x => x.PeriodMonth)
            .InclusiveBetween(1, 12).WithMessage(ValidationMessages.InvalidPeriodMonth);

        RuleFor(x => x.PeriodYear)
            .InclusiveBetween(2000, 2100).WithMessage(ValidationMessages.InvalidPeriodYear);
    }

    #endregion Constructors
}
