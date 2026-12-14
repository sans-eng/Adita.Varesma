using FluentValidation;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class CreateCommunityEventCommandValidator : AbstractValidator<CreateCommunityEventCommand>
{
    #region Constructors

    public CreateCommunityEventCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Judul kegiatan wajib diisi.")
            .MaximumLength(150).WithMessage("Judul kegiatan maksimal 150 karakter.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Deskripsi kegiatan wajib diisi.")
            .MaximumLength(3000).WithMessage("Deskripsi kegiatan maksimal 3000 karakter.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Lokasi kegiatan wajib diisi.")
            .MaximumLength(200).WithMessage("Lokasi kegiatan maksimal 200 karakter.");

        RuleFor(x => x.StartAtUtc)
            .NotEmpty().WithMessage("Waktu mulai kegiatan wajib diisi.");

        RuleFor(x => x.EndAtUtc)
            .GreaterThan(x => x.StartAtUtc)
            .When(x => x.EndAtUtc.HasValue)
            .WithMessage("Waktu selesai kegiatan harus setelah waktu mulai.");
    }

    #endregion Constructors
}