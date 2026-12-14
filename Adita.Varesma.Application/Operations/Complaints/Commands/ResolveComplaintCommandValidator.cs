using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class ResolveComplaintCommandValidator : AbstractValidator<ResolveComplaintCommand>
{
    #region Constructors

    public ResolveComplaintCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID aduan wajib diisi.");

        RuleFor(x => x.ResolutionNote)
            .NotEmpty().WithMessage("Catatan penyelesaian wajib diisi.")
            .MaximumLength(1000).WithMessage("Catatan penyelesaian maksimal 1000 karakter.");
    }

    #endregion Constructors
}