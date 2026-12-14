using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class ApproveLetterCommandValidator : AbstractValidator<ApproveLetterCommand>
{
    #region Constructors

    public ApproveLetterCommandValidator()
    {
        RuleFor(x => x.LetterId)
            .NotEmpty().WithMessage("ID surat wajib diisi.");

        RuleFor(x => x.RtRwCode)
            .NotEmpty().WithMessage("Kode RT/RW wajib diisi.")
            .MaximumLength(20).WithMessage("Kode RT/RW maksimal 20 karakter.");

        RuleFor(x => x.CustomLetterNumber)
            .MaximumLength(100).WithMessage("Nomor surat kustom maksimal 100 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.CustomLetterNumber));

        RuleFor(x => x.ValidUntil)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .When(x => x.ValidUntil.HasValue)
            .WithMessage("Tanggal masa berlaku surat tidak boleh di masa lalu.");
    }

    #endregion Constructors
}