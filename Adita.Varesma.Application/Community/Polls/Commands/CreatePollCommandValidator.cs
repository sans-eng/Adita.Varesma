using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class CreatePollCommandValidator : AbstractValidator<CreatePollCommand>
{
    #region Constructors

    public CreatePollCommandValidator()
    {
        RuleFor(x => x.Question)
            .NotEmpty().WithMessage(ValidationMessages.PollQuestionIsRequired)
            .MaximumLength(300).WithMessage(ValidationMessages.PollQuestionExceedMaxLength);

        RuleFor(x => x.ClosesAtUtc)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage(ValidationMessages.PollClosesAtMustBeInTheFuture);

        RuleFor(x => x.OptionLabels)
            .NotEmpty().WithMessage(ValidationMessages.PollOptionsAreRequired)
            .Must(options => options.Count >= 2)
            .WithMessage(ValidationMessages.PollMinimumOptions);

        RuleForEach(x => x.OptionLabels)
            .NotEmpty().WithMessage(ValidationMessages.PollOptionTextMustNotBeEmpty)
            .MaximumLength(150).WithMessage(ValidationMessages.PollOptionTextExceedMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage(ValidationMessages.PollDescriptionExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }

    #endregion Constructors
}