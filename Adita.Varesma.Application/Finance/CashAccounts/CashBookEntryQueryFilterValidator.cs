using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts;

public sealed class CashBookEntryQueryFilterValidator : AbstractValidator<CashBookEntryQueryFilter>
{
    #region Constructors

    public CashBookEntryQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<CashBookEntryQueryFilter>());

        RuleFor(x => x.Type)
            .IsInEnum()
            .When(x => x.Type.HasValue)
            .WithMessage(ValidationMessages.InvalidTransactionType);

        RuleFor(x => x.ToUtc)
            .GreaterThanOrEqualTo(x => x.FromUtc!.Value)
            .When(x => x.FromUtc.HasValue && x.ToUtc.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.MinAmount)
            .GreaterThanOrEqualTo(0m)
            .When(x => x.MinAmount.HasValue)
            .WithMessage(ValidationMessages.AmountFilterMustBeGreaterThanOrEqualToZero);

        RuleFor(x => x.MaxAmount)
            .GreaterThanOrEqualTo(0m)
            .When(x => x.MaxAmount.HasValue)
            .WithMessage(ValidationMessages.AmountFilterMustBeGreaterThanOrEqualToZero);

        RuleFor(x => x.MinAmount)
            .LessThanOrEqualTo(x => x.MaxAmount!.Value)
            .When(x => x.MinAmount.HasValue && x.MaxAmount.HasValue)
            .WithMessage(ValidationMessages.InvalidAmountRange);

        RuleFor(x => x.ReferenceCode)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.ReferenceCode))
            .WithMessage(ValidationMessages.ReferenceCodeFilterExceedMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Description))
            .WithMessage(ValidationMessages.DescriptionFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
