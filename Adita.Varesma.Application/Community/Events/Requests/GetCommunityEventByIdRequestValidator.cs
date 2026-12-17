using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Events.Requests
{
    public class GetCommunityEventByIdRequestValidator : AbstractValidator<GetCommunityEventByIdRequest>
    {
        #region Constructors
        public GetCommunityEventByIdRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
        }
        #endregion Constructors
    }
}
