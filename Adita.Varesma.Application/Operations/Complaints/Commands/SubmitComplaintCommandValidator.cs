using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class SubmitComplaintCommandValidator : AbstractValidator<SubmitComplaintCommand>
{
    #region Constructors

    public SubmitComplaintCommandValidator()
    {
        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Kategori aduan tidak valid.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Judul aduan wajib diisi.")
            .MaximumLength(150).WithMessage("Judul aduan maksimal 150 karakter.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Isi/deskripsi aduan wajib diisi.")
            .MaximumLength(2000).WithMessage("Deskripsi aduan maksimal 2000 karakter.");

        RuleFor(x => x.LocationNote)
            .MaximumLength(300).WithMessage("Catatan lokasi maksimal 300 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.LocationNote));

        RuleFor(x => x.PhotoPath)
            .MaximumLength(500).WithMessage("Path foto maksimal 500 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhotoPath));
    }

    #endregion Constructors
}