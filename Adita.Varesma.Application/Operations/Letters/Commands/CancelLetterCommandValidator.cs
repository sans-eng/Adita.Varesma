using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class CancelLetterCommandValidator : AbstractValidator<CancelLetterCommand>
{
    #region Constructors

    public CancelLetterCommandValidator()
    {
        RuleFor(x => x.LetterId)
            .NotEmpty().WithMessage("ID surat wajib diisi.");
    }

    #endregion Constructors
}