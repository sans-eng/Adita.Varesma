using FluentValidation;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class CancelCommunityEventCommandValidator : AbstractValidator<CancelCommunityEventCommand>
{
    #region Constructors

    public CancelCommunityEventCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID kegiatan wajib diisi.");
    }

    #endregion Constructors
}