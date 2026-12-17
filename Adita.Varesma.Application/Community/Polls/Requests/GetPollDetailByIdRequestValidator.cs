using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Requests;

public sealed class GetPollDetailByIdRequestValidator : AbstractValidator<GetPollDetailByIdRequest>
{
    #region Constructors

    public GetPollDetailByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);

        RuleFor(x => x.CurrentResidentId)
            .NotEqual(Guid.Empty)
            .When(x => x.CurrentResidentId.HasValue)
            .WithMessage(ValidationMessages.InvalidId);
    }

    #endregion Constructors
}
