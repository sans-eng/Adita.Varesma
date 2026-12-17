using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class CreateCashAccountCommandValidator : AbstractValidator<CreateCashAccountCommand>
{
    #region Constructors

    public CreateCashAccountCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.CashAccountNameIsRequired)
            .MaximumLength(100).WithMessage(ValidationMessages.CashAccountNameExceedMaxLength);

        RuleFor(x => x.InitialBalance)
            .GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.InitialBalanceMustNotBeNegative);

        RuleFor(x => x.AccountNumber)
            .MaximumLength(50).WithMessage(ValidationMessages.AccountNumberExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.AccountNumber));
    }

    #endregion Constructors
}