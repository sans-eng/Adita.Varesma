using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class CreatePollCommandValidator : AbstractValidator<CreatePollCommand>
{
    #region Constructors

    public CreatePollCommandValidator()
    {
        RuleFor(x => x.Question)
            .NotEmpty().WithMessage("Pertanyaan polling wajib diisi.")
            .MaximumLength(300).WithMessage("Pertanyaan polling maksimal 300 karakter.");

        RuleFor(x => x.ClosesAtUtc)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Waktu penutupan polling harus di masa mendatang.");

        RuleFor(x => x.OptionLabels)
            .NotEmpty().WithMessage("Pilihan polling wajib diisi.")
            .Must(options => options.Count >= 2)
            .WithMessage("Polling minimal harus memiliki 2 pilihan.");

        RuleForEach(x => x.OptionLabels)
            .NotEmpty().WithMessage("Teks pilihan polling tidak boleh kosong.")
            .MaximumLength(150).WithMessage("Teks pilihan polling maksimal 150 karakter.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Deskripsi polling maksimal 2000 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }

    #endregion Constructors
}