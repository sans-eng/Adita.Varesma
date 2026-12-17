using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Requests;

public sealed class HasResidentVotedRequestValidator : AbstractValidator<HasResidentVotedRequest>
{
    #region Constructors

    public HasResidentVotedRequestValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage(ValidationMessages.PollIdIsRequired);

        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage(ValidationMessages.ResidentIdIsRequired);
    }

    #endregion Constructors
}
