using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class SubmitLetterCommandValidator : AbstractValidator<SubmitLetterCommand>
{
    #region Constructors

    public SubmitLetterCommandValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage(ValidationMessages.RequesterResidentIdIsRequired);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage(ValidationMessages.InvalidLetterType);

        RuleFor(x => x.Purpose)
            .MaximumLength(500).WithMessage(ValidationMessages.LetterPurposeExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Purpose));

        RuleFor(x => x.Destination)
            .MaximumLength(300).WithMessage(ValidationMessages.LetterDestinationExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Destination));

        RuleFor(x => x.AdditionalNotes)
            .MaximumLength(1000).WithMessage(ValidationMessages.AdditionalNotesExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.AdditionalNotes));
    }

    #endregion Constructors
}