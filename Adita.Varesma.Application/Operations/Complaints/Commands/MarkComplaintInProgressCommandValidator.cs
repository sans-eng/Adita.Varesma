using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class MarkComplaintInProgressCommandValidator : AbstractValidator<MarkComplaintInProgressCommand>
{
    #region Constructors

    public MarkComplaintInProgressCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.ComplaintIdIsRequired);

        RuleFor(x => x.Response)
            .MaximumLength(1000).WithMessage(ValidationMessages.ResponseExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Response));
    }

    #endregion Constructors
}