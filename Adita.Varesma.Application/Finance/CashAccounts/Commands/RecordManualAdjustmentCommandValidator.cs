using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class RecordManualAdjustmentCommandValidator : AbstractValidator<RecordManualAdjustmentCommand>
{
    #region Constructors

    public RecordManualAdjustmentCommandValidator()
    {
        RuleFor(x => x.CashAccountId)
            .NotEmpty().WithMessage(ValidationMessages.CashAccountIdIsRequired);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage(ValidationMessages.InvalidTransactionType);

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage(ValidationMessages.AdjustmentAmountMustBeGreaterThanZero);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage(ValidationMessages.AdjustmentDescriptionIsRequired)
            .MaximumLength(500).WithMessage(ValidationMessages.AdjustmentDescriptionExceedMaxLength);

        RuleFor(x => x.ReferenceCode)
            .MaximumLength(50).WithMessage(ValidationMessages.ReferenceCodeExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ReferenceCode));
    }

    #endregion Constructors
}