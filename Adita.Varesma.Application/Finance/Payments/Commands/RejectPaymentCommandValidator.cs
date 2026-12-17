using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class RejectPaymentCommandValidator : AbstractValidator<RejectPaymentCommand>
{
    #region Constructors

    public RejectPaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotEmpty().WithMessage(ValidationMessages.PaymentIdIsRequired);

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage(ValidationMessages.RejectionReasonIsRequired)
            .MaximumLength(500).WithMessage(ValidationMessages.RejectionReasonExceedMaxLength);
    }

    #endregion Constructors
}