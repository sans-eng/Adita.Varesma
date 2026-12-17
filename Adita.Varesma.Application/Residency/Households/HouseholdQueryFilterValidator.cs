using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Households;

public sealed class HouseholdQueryFilterValidator : AbstractValidator<HouseholdQueryFilter>
{
    #region Constructors

    public HouseholdQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<HouseholdQueryFilter>());

        RuleFor(x => x.HouseNumber)
            .MaximumLength(20)
            .When(x => !string.IsNullOrWhiteSpace(x.HouseNumber))
            .WithMessage(ValidationMessages.HouseNumberFilterExceedMaxLength);

        RuleFor(x => x.FamilyCardNumber)
            .MaximumLength(16)
            .When(x => !string.IsNullOrWhiteSpace(x.FamilyCardNumber))
            .WithMessage(ValidationMessages.FamilyCardNumberFilterExceedMaxLength);

        RuleFor(x => x.OccupancyStatus)
            .IsInEnum()
            .When(x => x.OccupancyStatus.HasValue)
            .WithMessage(ValidationMessages.InvalidOccupancyStatus);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
