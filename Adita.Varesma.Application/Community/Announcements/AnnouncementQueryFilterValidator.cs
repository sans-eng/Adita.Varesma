using Adita.Varesma.Application.Common.Pagination;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Announcements;

public sealed class AnnouncementQueryFilterValidator : AbstractValidator<AnnouncementQueryFilter>
{
    #region Constructors

    public AnnouncementQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<AnnouncementQueryFilter>());

        RuleFor(x => x.Category)
            .IsInEnum()
            .When(x => x.Category.HasValue)
            .WithMessage("Kategori pengumuman tidak valid.");

        RuleFor(x => x.Title)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Title))
            .WithMessage("Filter judul maksimal 150 karakter.");

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage("Kata kunci pencarian maksimal 150 karakter.");

        RuleFor(x => x.PublishedToUtc)
            .GreaterThanOrEqualTo(x => x.PublishedFromUtc!.Value)
            .When(x => x.PublishedFromUtc.HasValue && x.PublishedToUtc.HasValue)
            .WithMessage("Tanggal akhir publikasi tidak boleh sebelum tanggal mulai.");
    }

    #endregion Constructors
}