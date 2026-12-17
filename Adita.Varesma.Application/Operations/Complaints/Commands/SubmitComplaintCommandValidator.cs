using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class SubmitComplaintCommandValidator : AbstractValidator<SubmitComplaintCommand>
{
    #region Constructors

    public SubmitComplaintCommandValidator()
    {
        RuleFor(x => x.Category)
            .IsInEnum().WithMessage(ValidationMessages.InvalidComplaintCategory);

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.ComplaintTitleIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.ComplaintTitleExceedMaxLength);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage(ValidationMessages.ComplaintDescriptionIsRequired)
            .MaximumLength(2000).WithMessage(ValidationMessages.ComplaintDescriptionExceedMaxLength);

        RuleFor(x => x.LocationNote)
            .MaximumLength(300).WithMessage(ValidationMessages.LocationNoteExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.LocationNote));

        RuleFor(x => x.PhotoPath)
            .MaximumLength(500).WithMessage(ValidationMessages.PhotoPathExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.PhotoPath));
    }

    #endregion Constructors
}