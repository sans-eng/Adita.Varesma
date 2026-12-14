using FluentValidation;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class RescheduleCommunityEventCommandValidator : AbstractValidator<RescheduleCommunityEventCommand>
{
    #region Constructors

    public RescheduleCommunityEventCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID kegiatan wajib diisi.");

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