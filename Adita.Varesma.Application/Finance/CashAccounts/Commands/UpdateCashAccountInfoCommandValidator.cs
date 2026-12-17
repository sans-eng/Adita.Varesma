using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class UpdateCashAccountInfoCommandValidator : AbstractValidator<UpdateCashAccountInfoCommand>
{
    #region Constructors

    public UpdateCashAccountInfoCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.CashAccountIdIsRequired);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.CashAccountNameIsRequired)
            .MaximumLength(100).WithMessage(ValidationMessages.CashAccountNameExceedMaxLength);

        RuleFor(x => x.AccountNumber)
            .MaximumLength(50).WithMessage(ValidationMessages.AccountNumberExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.AccountNumber));
    }

    #endregion Constructors
}