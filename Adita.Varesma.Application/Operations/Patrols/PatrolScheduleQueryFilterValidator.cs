using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols;

public sealed class PatrolScheduleQueryFilterValidator : AbstractValidator<PatrolScheduleQueryFilter>
{
    #region Constructors

    public PatrolScheduleQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<PatrolScheduleQueryFilter>());

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.GroupName)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.GroupName))
            .WithMessage(ValidationMessages.GroupNameFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
