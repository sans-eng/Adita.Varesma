using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers;

public sealed class CommitteeMemberQueryFilterValidator : AbstractValidator<CommitteeMemberQueryFilter>
{
    #region Constructors

    public CommitteeMemberQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<CommitteeMemberQueryFilter>());

        RuleFor(x => x.Position)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Position))
            .WithMessage(ValidationMessages.PositionFilterExceedMaxLength);

        RuleFor(x => x.Period)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.Period))
            .WithMessage(ValidationMessages.PeriodFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
