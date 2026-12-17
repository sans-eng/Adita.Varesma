using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Events
{
    public class CommunityEventQueryFilterValidator : AbstractValidator<CommunityEventQueryFilter>
    {
        #region Constructors
        public CommunityEventQueryFilterValidator()
        {
            Include(new PaginatedFilterValidator<CommunityEventQueryFilter>());

            RuleFor(x => x.Title)
                .MaximumLength(150)
                .When(x => !string.IsNullOrWhiteSpace(x.Title))
                .WithMessage(ValidationMessages.TitleFilterExceedMaxLength);

            RuleFor(x => x.Location)
                .MaximumLength(150)
                .When(x => !string.IsNullOrWhiteSpace(x.Location))
                .WithMessage(ValidationMessages.LocationFilterExceedMaxLength);

            RuleFor(x => x.Search)
                .MaximumLength(150)
                .When(x => !string.IsNullOrWhiteSpace(x.Search))
                .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);

            RuleFor(x => x.EndAtUtc)
                .GreaterThanOrEqualTo(x => x.StartAtUtc!.Value)
                .When(x => x.StartAtUtc.HasValue && x.EndAtUtc.HasValue)
                .WithMessage(ValidationMessages.EventEndDateBeforeStartDateIsNotAllowed);
        }
        #endregion Constructors
    }
}
