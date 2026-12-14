using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class MarkComplaintInProgressCommandValidator : AbstractValidator<MarkComplaintInProgressCommand>
{
    #region Constructors

    public MarkComplaintInProgressCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID aduan wajib diisi.");

        RuleFor(x => x.Response)
            .MaximumLength(1000).WithMessage("Tanggapan maksimal 1000 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.Response));
    }

    #endregion Constructors
}