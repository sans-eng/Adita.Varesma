using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class SubmitAssetLoanCommandValidator : AbstractValidator<SubmitAssetLoanCommand>
{
    #region Constructors

    public SubmitAssetLoanCommandValidator()
    {
        RuleFor(x => x.BorrowerResidentId)
            .NotEmpty().WithMessage(ValidationMessages.BorrowerResidentIdIsRequired);

        RuleFor(x => x.Purpose)
            .NotEmpty().WithMessage(ValidationMessages.LoanPurposeIsRequired)
            .MaximumLength(500).WithMessage(ValidationMessages.LoanPurposeExceedMaxLength);

        RuleFor(x => x.ExpectedReturnDate)
            .GreaterThanOrEqualTo(x => x.BorrowDate)
            .WithMessage(ValidationMessages.ReturnDateBeforeBorrowDateIsNotAllowed);

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage(ValidationMessages.LoanItemsAreRequired);

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.AssetId)
                .NotEmpty().WithMessage(ValidationMessages.AssetIdIsRequired);

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage(ValidationMessages.LoanQuantityMustBeGreaterThanZero);
        });
    }

    #endregion Constructors
}