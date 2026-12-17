using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed class HasHeadOfHouseholdRequestValidator : AbstractValidator<HasHeadOfHouseholdRequest>
{
    #region Constructors

    public HasHeadOfHouseholdRequestValidator()
    {
        RuleFor(x => x.HouseholdId)
            .NotEmpty().WithMessage(ValidationMessages.HouseholdIdIsRequired);

        RuleFor(x => x.ExcludeResidentId)
            .NotEqual(Guid.Empty)
            .When(x => x.ExcludeResidentId.HasValue)
            .WithMessage(ValidationMessages.InvalidId);
    }

    #endregion Constructors
}
