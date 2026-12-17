using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class ResolveComplaintCommandValidator : AbstractValidator<ResolveComplaintCommand>
{
    #region Constructors

    public ResolveComplaintCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.ComplaintIdIsRequired);

        RuleFor(x => x.ResolutionNote)
            .NotEmpty().WithMessage(ValidationMessages.ResolutionNoteIsRequired)
            .MaximumLength(1000).WithMessage(ValidationMessages.ResolutionNoteExceedMaxLength);
    }

    #endregion Constructors
}