using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class SetCashAccountActiveStatusCommandValidator : AbstractValidator<SetCashAccountActiveStatusCommand>
{
    #region Constructors

    public SetCashAccountActiveStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.CashAccountIdIsRequired);
    }

    #endregion Constructors
}