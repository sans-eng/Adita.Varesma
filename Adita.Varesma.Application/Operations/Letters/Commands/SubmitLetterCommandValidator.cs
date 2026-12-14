using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed class SubmitLetterCommandValidator : AbstractValidator<SubmitLetterCommand>
{
    #region Constructors

    public SubmitLetterCommandValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("ID pemohon wajib diisi.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Jenis surat tidak valid.");

        RuleFor(x => x.Purpose)
            .MaximumLength(500).WithMessage("Keperluan surat maksimal 500 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.Purpose));

        RuleFor(x => x.Destination)
            .MaximumLength(300).WithMessage("Tujuan instansi/surat maksimal 300 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.Destination));

        RuleFor(x => x.AdditionalNotes)
            .MaximumLength(1000).WithMessage("Catatan tambahan maksimal 1000 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.AdditionalNotes));
    }

    #endregion Constructors
}