using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Organization.Commands
{
    public class UpdateNeighborhoodBrandingCommandValidator : AbstractValidator<UpdateNeighborhoodBrandingCommand>
    {
        #region Constructors
        public UpdateNeighborhoodBrandingCommandValidator()
        {
            RuleFor(x => x.LogoPath)
                .Must(x => !string.IsNullOrEmpty(x) && !x.Any(c => Path.GetInvalidPathChars().Contains(c)))
                .WithMessage(ValidationMessages.LogoPathHasInvalidCharacter)
                .MaximumLength(200).WithMessage(ValidationMessages.LogoPathExceedMaxLength);
            RuleFor(x => x.StampPath)
                .Must(x => !string.IsNullOrEmpty(x) && !x.Any(c => Path.GetInvalidPathChars().Contains(c)))
                .WithMessage(ValidationMessages.StampPathHasInvalidCharacter)
                .MaximumLength(200).WithMessage(ValidationMessages.StampPathExceedMaxLength);
        }
        #endregion Constructors
    }
}
