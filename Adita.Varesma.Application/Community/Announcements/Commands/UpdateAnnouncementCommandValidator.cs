using FluentValidation;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class UpdateAnnouncementCommandValidator : AbstractValidator<UpdateAnnouncementCommand>
{
    #region Constructors

    public UpdateAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID pengumuman wajib diisi.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Judul pengumuman wajib diisi.")
            .MaximumLength(150).WithMessage("Judul pengumuman maksimal 150 karakter.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Isi pengumuman wajib diisi.")
            .MaximumLength(5000).WithMessage("Isi pengumuman maksimal 5000 karakter.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Kategori pengumuman tidak valid.");

        RuleFor(x => x.AttachmentPath)
            .MaximumLength(500).WithMessage("Path lampiran maksimal 500 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.AttachmentPath));
    }

    #endregion Constructors
}