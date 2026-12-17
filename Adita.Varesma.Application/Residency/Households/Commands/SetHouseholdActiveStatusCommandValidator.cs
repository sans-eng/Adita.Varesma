using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class SetHouseholdActiveStatusCommandValidator : AbstractValidator<SetHouseholdActiveStatusCommand>
{
    #region Constructors

    public SetHouseholdActiveStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.HouseholdIdIsRequired);
    }

    #endregion Constructors
}