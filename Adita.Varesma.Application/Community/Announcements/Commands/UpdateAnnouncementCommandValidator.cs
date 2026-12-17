using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Announcements.Commands;

public sealed class UpdateAnnouncementCommandValidator : AbstractValidator<UpdateAnnouncementCommand>
{
    #region Constructors

    public UpdateAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.AnnouncementIdIsRequired);

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.AnnouncementTitleIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.AnnouncementTitleExceedMaxLength);

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage(ValidationMessages.AnnouncementContentIsRequired)
            .MaximumLength(5000).WithMessage(ValidationMessages.AnnouncementContentExceedMaxLength);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage(ValidationMessages.InvalidAnnouncementCategory);

        RuleFor(x => x.AttachmentPath)
            .MaximumLength(500).WithMessage(ValidationMessages.AttachmentPathExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.AttachmentPath));
    }

    #endregion Constructors
}