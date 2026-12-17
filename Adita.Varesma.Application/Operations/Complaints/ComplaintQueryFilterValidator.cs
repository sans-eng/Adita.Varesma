using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints;

public sealed class ComplaintQueryFilterValidator : AbstractValidator<ComplaintQueryFilter>
{
    #region Constructors

    public ComplaintQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<ComplaintQueryFilter>());

        RuleFor(x => x.Category)
            .IsInEnum()
            .When(x => x.Category.HasValue)
            .WithMessage(ValidationMessages.InvalidComplaintCategory);

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue)
            .WithMessage(ValidationMessages.InvalidComplaintStatus);

        RuleFor(x => x.CreatedToUtc)
            .GreaterThanOrEqualTo(x => x.CreatedFromUtc!.Value)
            .When(x => x.CreatedFromUtc.HasValue && x.CreatedToUtc.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.Title)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Title))
            .WithMessage(ValidationMessages.TitleFilterExceedMaxLength);

        RuleFor(x => x.LocationNote)
            .MaximumLength(300)
            .When(x => !string.IsNullOrWhiteSpace(x.LocationNote))
            .WithMessage(ValidationMessages.LocationNoteFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
