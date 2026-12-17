using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CreateSingleBillCommandValidator : AbstractValidator<CreateSingleBillCommand>
{
    #region Constructors

    public CreateSingleBillCommandValidator()
    {
        RuleFor(x => x.HouseholdId)
            .NotEmpty().WithMessage(ValidationMessages.HouseholdIdIsRequired);

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.BillTitleIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.BillTitleExceedMaxLength);

        RuleFor(x => x.PeriodMonth)
            .InclusiveBetween(1, 12).WithMessage(ValidationMessages.InvalidPeriodMonth);

        RuleFor(x => x.PeriodYear)
            .InclusiveBetween(2000, 2100).WithMessage(ValidationMessages.InvalidPeriodYear);

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage(ValidationMessages.BillAmountMustBeGreaterThanZero);

        RuleFor(x => x.DueDate)
            .NotEmpty().WithMessage(ValidationMessages.DueDateIsRequired);
    }

    #endregion Constructors
}