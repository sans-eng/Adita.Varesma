using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class AddPollOptionCommandValidator : AbstractValidator<AddPollOptionCommand>
{
    #region Constructors

    public AddPollOptionCommandValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage("ID polling wajib diisi.");

        RuleFor(x => x.Label)
            .NotEmpty().WithMessage("Teks pilihan polling wajib diisi.")
            .MaximumLength(150).WithMessage("Teks pilihan polling maksimal 150 karakter.");
    }

    #endregion Constructors
}