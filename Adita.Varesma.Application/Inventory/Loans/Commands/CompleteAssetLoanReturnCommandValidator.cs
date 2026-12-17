using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class CompleteAssetLoanReturnCommandValidator : AbstractValidator<CompleteAssetLoanReturnCommand>
{
    #region Constructors

    public CompleteAssetLoanReturnCommandValidator()
    {
        RuleFor(x => x.LoanId)
            .NotEmpty().WithMessage(ValidationMessages.LoanIdIsRequired);

        RuleFor(x => x.ReturnedItems)
            .NotEmpty().WithMessage(ValidationMessages.ReturnedItemsAreRequired);

        RuleForEach(x => x.ReturnedItems).ChildRules(item =>
        {
            item.RuleFor(i => i.AssetId)
                .NotEmpty().WithMessage(ValidationMessages.AssetIdIsRequired);

            item.RuleFor(i => i.GoodQuantity)
                .GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.GoodQuantityMustNotBeNegative);

            item.RuleFor(i => i.DamagedQuantity)
                .GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.DamagedQuantityMustNotBeNegative);

            item.RuleFor(i => i)
                .Must(i => i.GoodQuantity + i.DamagedQuantity > 0)
                .WithMessage(ValidationMessages.TotalReturnedQuantityMustBeGreaterThanZero);

            item.RuleFor(i => i.ConditionNote)
                .MaximumLength(500).WithMessage(ValidationMessages.ConditionNoteExceedMaxLength)
                .When(i => !string.IsNullOrWhiteSpace(i.ConditionNote));
        });
    }

    #endregion Constructors
}