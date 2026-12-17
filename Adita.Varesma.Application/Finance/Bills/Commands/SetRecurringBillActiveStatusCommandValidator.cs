using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class SetRecurringBillActiveStatusCommandValidator : AbstractValidator<SetRecurringBillActiveStatusCommand>
{
    #region Constructors

    public SetRecurringBillActiveStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.RecurringBillIdIsRequired);
    }

    #endregion Constructors
}