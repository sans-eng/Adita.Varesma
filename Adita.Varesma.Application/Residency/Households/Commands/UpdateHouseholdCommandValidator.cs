using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class UpdateHouseholdCommandValidator : AbstractValidator<UpdateHouseholdCommand>
{
    #region Constructors

    public UpdateHouseholdCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.HouseholdIdIsRequired);

        RuleFor(x => x.HouseNumber)
            .NotEmpty().WithMessage(ValidationMessages.HouseNumberIsRequired)
            .MaximumLength(20).WithMessage(ValidationMessages.HouseNumberExceedMaxLength);

        RuleFor(x => x.FamilyCardNumber)
            .NotEmpty().WithMessage(ValidationMessages.FamilyCardNumberIsRequired)
            .Length(16).WithMessage(ValidationMessages.FamilyCardNumberMustBe16Digits)
            .Matches("^[0-9]{16}$").WithMessage(ValidationMessages.FamilyCardNumberMustBeNumeric);

        RuleFor(x => x.OccupancyStatus)
            .IsInEnum().WithMessage(ValidationMessages.InvalidOccupancyStatus);
    }

    #endregion Constructors
}