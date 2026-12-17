using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed class GetAnnouncementsRequestValidator : AbstractValidator<GetAnnouncementsRequest>
{
    #region Constructors

    public GetAnnouncementsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new AnnouncementQueryFilterValidator());
    }

    #endregion Constructors
}