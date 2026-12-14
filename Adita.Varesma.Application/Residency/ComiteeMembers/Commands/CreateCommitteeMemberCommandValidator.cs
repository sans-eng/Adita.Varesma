using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class CreateCommitteeMemberCommandValidator : AbstractValidator<CreateCommitteeMemberCommand>
{
    #region Constructors

    public CreateCommitteeMemberCommandValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("ID warga wajib diisi.");

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("Jabatan pengurus wajib diisi.")
            .MaximumLength(100).WithMessage("Jabatan pengurus maksimal 100 karakter.");

        RuleFor(x => x.Period)
            .NotEmpty().WithMessage("Periode kepengurusan wajib diisi.")
            .MaximumLength(50).WithMessage("Periode kepengurusan maksimal 50 karakter.");
    }

    #endregion Constructors
}