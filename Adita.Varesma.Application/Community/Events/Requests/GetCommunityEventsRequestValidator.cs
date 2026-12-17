using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Events.Requests
{
    public class GetCommunityEventsRequestValidator : AbstractValidator<GetCommunityEventsRequest>
    {
        #region Constructors
        public GetCommunityEventsRequestValidator()
        {
            RuleFor(x => x.Filter)
                .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
                .SetValidator(new CommunityEventQueryFilterValidator());
        }
        #endregion Constructors
    }
}
