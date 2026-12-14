using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class UpdateCommitteeMemberCommandValidator : AbstractValidator<UpdateCommitteeMemberCommand>
{
    #region Constructors

    public UpdateCommitteeMemberCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID pengurus wajib diisi.");

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("Jabatan pengurus wajib diisi.")
            .MaximumLength(100).WithMessage("Jabatan pengurus maksimal 100 karakter.");

        RuleFor(x => x.Period)
            .NotEmpty().WithMessage("Periode kepengurusan wajib diisi.")
            .MaximumLength(50).WithMessage("Periode kepengurusan maksimal 50 karakter.");
    }

    #endregion Constructors
}