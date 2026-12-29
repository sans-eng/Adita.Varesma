using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Organization.Commands
{
    public sealed class UpdateNeighborhoodProfileCommandValidator : AbstractValidator<UpdateNeighborhoodProfileCommand>
    {
        #region Constructors
        public UpdateNeighborhoodProfileCommandValidator()
        {
            RuleFor(x => x.RtRwCode)
                .NotEmpty().WithMessage(ValidationMessages.RtRwCodeIsRequired)
                .MaximumLength(10).WithMessage(ValidationMessages.RtRwCodeExceedMaxLength);

            RuleFor(x => x.NeighborhoodName)
                .NotEmpty().WithMessage(ValidationMessages.NeighborhoodNameIsRequired)
                .MaximumLength(100).WithMessage(ValidationMessages.NeighborhoodNameExceedMaxLength);

        }
        #endregion Constructors
    }
}
