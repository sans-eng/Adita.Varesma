using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Requests;

public sealed class GetPollsRequestValidator : AbstractValidator<GetPollsRequest>
{
    #region Constructors

    public GetPollsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new PollQueryFilterValidator());
    }

    #endregion Constructors
}
