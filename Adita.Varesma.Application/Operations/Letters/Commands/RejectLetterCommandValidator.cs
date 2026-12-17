using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class RejectLetterCommandValidator : AbstractValidator<RejectLetterCommand>
{
    #region Constructors

    public RejectLetterCommandValidator()
    {
        RuleFor(x => x.LetterId)
            .NotEmpty().WithMessage(ValidationMessages.LetterIdIsRequired);

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage(ValidationMessages.RejectionReasonIsRequired)
            .MaximumLength(500).WithMessage(ValidationMessages.RejectionReasonExceedMaxLength);
    }

    #endregion Constructors
}