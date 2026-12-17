using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class RejectAssetLoanCommandValidator : AbstractValidator<RejectAssetLoanCommand>
{
    #region Constructors

    public RejectAssetLoanCommandValidator()
    {
        RuleFor(x => x.LoanId)
            .NotEmpty().WithMessage(ValidationMessages.LoanIdIsRequired);

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage(ValidationMessages.RejectionReasonIsRequired)
            .MaximumLength(500).WithMessage(ValidationMessages.RejectionReasonExceedMaxLength);
    }

    #endregion Constructors
}