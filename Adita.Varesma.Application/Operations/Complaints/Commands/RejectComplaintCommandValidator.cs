using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class RejectComplaintCommandValidator : AbstractValidator<RejectComplaintCommand>
{
    #region Constructors

    public RejectComplaintCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.ComplaintIdIsRequired);

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage(ValidationMessages.RejectionReasonIsRequired)
            .MaximumLength(500).WithMessage(ValidationMessages.RejectionReasonExceedMaxLength);
    }

    #endregion Constructors
}