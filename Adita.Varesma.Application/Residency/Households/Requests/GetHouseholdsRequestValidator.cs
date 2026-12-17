using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed class GetHouseholdsRequestValidator : AbstractValidator<GetHouseholdsRequest>
{
    #region Constructors

    public GetHouseholdsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new HouseholdQueryFilterValidator());
    }

    #endregion Constructors
}
