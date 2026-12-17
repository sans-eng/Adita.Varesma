using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Announcements;

public sealed class AnnouncementQueryFilterValidator : AbstractValidator<AnnouncementQueryFilter>
{
    #region Constructors

    public AnnouncementQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<AnnouncementQueryFilter>());

        RuleFor(x => x.Category)
            .IsInEnum()
            .When(x => x.Category.HasValue)
            .WithMessage(ValidationMessages.InvalidAnnouncementCategory);

        RuleFor(x => x.Title)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Title))
            .WithMessage(ValidationMessages.TitleFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);

        RuleFor(x => x.PublishedToUtc)
            .GreaterThanOrEqualTo(x => x.PublishedFromUtc!.Value)
            .When(x => x.PublishedFromUtc.HasValue && x.PublishedToUtc.HasValue)
            .WithMessage(ValidationMessages.PublishEndDateBeforePublishStartDateIsNotAllowed);
    }

    #endregion Constructors
}