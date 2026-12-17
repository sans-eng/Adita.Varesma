using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class CreateCommunityEventCommandValidator : AbstractValidator<CreateCommunityEventCommand>
{
    #region Constructors

    public CreateCommunityEventCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.EventTitleIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.EventTitleExceedMaxLength);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage(ValidationMessages.EventDescriptionIsRequired)
            .MaximumLength(3000).WithMessage(ValidationMessages.EventDescriptionExceedMaxLength);

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage(ValidationMessages.EventLocationIsRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.EventLocationExceedMaxLength);

        RuleFor(x => x.StartAtUtc)
            .NotEmpty().WithMessage(ValidationMessages.EventStartAtIsRequired);

        RuleFor(x => x.EndAtUtc)
            .GreaterThan(x => x.StartAtUtc)
            .When(x => x.EndAtUtc.HasValue)
            .WithMessage(ValidationMessages.EventEndAtMustBeAfterStartAt);
    }

    #endregion Constructors
}