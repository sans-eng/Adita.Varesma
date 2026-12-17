using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class CreateResidentCommandValidator : AbstractValidator<CreateResidentCommand>
{
    #region Constructors

    public CreateResidentCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage(ValidationMessages.FullNameIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.FullNameExceedMaxLength);

        RuleFor(x => x.NationalIdValue)
            .NotEmpty().WithMessage(ValidationMessages.NationalIdIsRequired)
            .Length(16).WithMessage(ValidationMessages.NationalIdMustBe16Digits)
            .Matches("^[0-9]{16}$").WithMessage(ValidationMessages.NationalIdMustBeNumeric);

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage(ValidationMessages.InvalidFamilyRole);
    }

    #endregion Constructors
}