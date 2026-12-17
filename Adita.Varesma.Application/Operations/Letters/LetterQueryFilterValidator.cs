using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters;

public sealed class LetterQueryFilterValidator : AbstractValidator<LetterQueryFilter>
{
    #region Constructors

    public LetterQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<LetterQueryFilter>());

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue)
            .WithMessage(ValidationMessages.InvalidLetterStatus);

        RuleFor(x => x.Type)
            .IsInEnum()
            .When(x => x.Type.HasValue)
            .WithMessage(ValidationMessages.InvalidLetterType);

        RuleFor(x => x.Classification)
            .IsInEnum()
            .When(x => x.Classification.HasValue)
            .WithMessage(ValidationMessages.InvalidLetterClassification);

        RuleFor(x => x.RequestedToUtc)
            .GreaterThanOrEqualTo(x => x.RequestedFromUtc!.Value)
            .When(x => x.RequestedFromUtc.HasValue && x.RequestedToUtc.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.ValidUntilTo)
            .GreaterThanOrEqualTo(x => x.ValidUntilFrom!.Value)
            .When(x => x.ValidUntilFrom.HasValue && x.ValidUntilTo.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.LetterNumber)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.LetterNumber))
            .WithMessage(ValidationMessages.LetterNumberFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
