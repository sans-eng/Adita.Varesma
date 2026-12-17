using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class ApproveLetterCommandValidator : AbstractValidator<ApproveLetterCommand>
{
    #region Constructors

    public ApproveLetterCommandValidator()
    {
        RuleFor(x => x.LetterId)
            .NotEmpty().WithMessage(ValidationMessages.LetterIdIsRequired);

        RuleFor(x => x.RtRwCode)
            .NotEmpty().WithMessage(ValidationMessages.RtRwCodeIsRequired)
            .MaximumLength(20).WithMessage(ValidationMessages.RtRwCodeExceedMaxLength);

        RuleFor(x => x.CustomLetterNumber)
            .MaximumLength(100).WithMessage(ValidationMessages.CustomLetterNumberExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.CustomLetterNumber));

        RuleFor(x => x.ValidUntil)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .When(x => x.ValidUntil.HasValue)
            .WithMessage(ValidationMessages.LetterValidUntilMustNotBeInThePast);
    }

    #endregion Constructors
}