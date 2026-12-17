using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Expenses;

public sealed class ExpenseQueryFilterValidator : AbstractValidator<ExpenseQueryFilter>
{
    #region Constructors

    public ExpenseQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<ExpenseQueryFilter>());

        RuleFor(x => x.Category)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Category))
            .WithMessage(ValidationMessages.CategoryFilterExceedMaxLength);

        RuleFor(x => x.Title)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Title))
            .WithMessage(ValidationMessages.TitleFilterExceedMaxLength);

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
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

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
