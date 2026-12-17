using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class ApproveAssetLoanCommandValidator : AbstractValidator<ApproveAssetLoanCommand>
{
    #region Constructors

    public ApproveAssetLoanCommandValidator()
    {
        RuleFor(x => x.LoanId)
            .NotEmpty().WithMessage(ValidationMessages.LoanIdIsRequired);
    }

    #endregion Constructors
}