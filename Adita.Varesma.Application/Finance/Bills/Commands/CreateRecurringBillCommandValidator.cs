using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CreateRecurringBillCommandValidator : AbstractValidator<CreateRecurringBillCommand>
{
    #region Constructors

    public CreateRecurringBillCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.RecurringBillTitleIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.RecurringBillTitleExceedMaxLength);

        RuleFor(x => x.DefaultAmount)
            .GreaterThan(0).WithMessage(ValidationMessages.RecurringBillAmountMustBeGreaterThanZero);

        RuleFor(x => x.DueDayOfMonth)
            .InclusiveBetween(1, 31).WithMessage(ValidationMessages.InvalidDueDayOfMonth);
    }

    #endregion Constructors
}