using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class AssignResidentToHouseholdCommandValidator : AbstractValidator<AssignResidentToHouseholdCommand>
{
    #region Constructors

    public AssignResidentToHouseholdCommandValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage(ValidationMessages.ResidentIdIsRequired);

        RuleFor(x => x.HouseholdId)
            .NotEmpty().WithMessage(ValidationMessages.HouseholdIdIsRequired);

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage(ValidationMessages.InvalidFamilyRole);
    }

    #endregion Constructors
}