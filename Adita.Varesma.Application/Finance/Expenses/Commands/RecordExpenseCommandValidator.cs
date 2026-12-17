using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Expenses.Commands;

public sealed class RecordExpenseCommandValidator : AbstractValidator<RecordExpenseCommand>
{
    #region Constructors

    public RecordExpenseCommandValidator()
    {
        RuleFor(x => x.CashAccountId)
            .NotEmpty().WithMessage(ValidationMessages.CashAccountIdIsRequired);

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage(ValidationMessages.ExpenseCategoryIsRequired)
            .MaximumLength(100).WithMessage(ValidationMessages.ExpenseCategoryExceedMaxLength);

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.ExpenseTitleIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.ExpenseTitleExceedMaxLength);

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage(ValidationMessages.ExpenseAmountMustBeGreaterThanZero);

        RuleFor(x => x.ExpenseDate)
            .NotEmpty().WithMessage(ValidationMessages.ExpenseDateIsRequired);

        RuleFor(x => x.ReceiptImagePath)
            .MaximumLength(500).WithMessage(ValidationMessages.ReceiptImagePathExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ReceiptImagePath));
    }

    #endregion Constructors
}