using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed class RescheduleCommunityEventCommandValidator : AbstractValidator<RescheduleCommunityEventCommand>
{
    #region Constructors

    public RescheduleCommunityEventCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.EventIdIsRequired);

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