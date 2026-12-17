using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class SubmitPaymentCommandValidator : AbstractValidator<SubmitPaymentCommand>
{
    #region Constructors

    public SubmitPaymentCommandValidator()
    {
        RuleFor(x => x.BillId)
            .NotEmpty().WithMessage(ValidationMessages.BillIdIsRequired);

        RuleFor(x => x.CashAccountId)
            .NotEmpty().WithMessage(ValidationMessages.CashAccountIdIsRequired);

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage(ValidationMessages.PaymentAmountMustBeGreaterThanZero);

        RuleFor(x => x.Method)
            .IsInEnum().WithMessage(ValidationMessages.InvalidPaymentMethod);

        RuleFor(x => x.ProofImagePath)
            .MaximumLength(500).WithMessage(ValidationMessages.PaymentProofPathExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ProofImagePath));
    }

    #endregion Constructors
}