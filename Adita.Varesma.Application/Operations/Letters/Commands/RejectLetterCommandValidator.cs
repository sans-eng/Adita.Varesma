using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class RejectLetterCommandValidator : AbstractValidator<RejectLetterCommand>
{
    #region Constructors

    public RejectLetterCommandValidator()
    {
        RuleFor(x => x.LetterId)
            .NotEmpty().WithMessage("ID surat wajib diisi.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Alasan penolakan wajib diisi.")
            .MaximumLength(500).WithMessage("Alasan penolakan maksimal 500 karakter.");
    }

    #endregion Constructors
}