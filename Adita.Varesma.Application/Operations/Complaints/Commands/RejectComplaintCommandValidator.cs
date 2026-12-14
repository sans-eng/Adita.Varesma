using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class RejectComplaintCommandValidator : AbstractValidator<RejectComplaintCommand>
{
    #region Constructors

    public RejectComplaintCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID aduan wajib diisi.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Alasan penolakan wajib diisi.")
            .MaximumLength(500).WithMessage("Alasan penolakan maksimal 500 karakter.");
    }

    #endregion Constructors
}