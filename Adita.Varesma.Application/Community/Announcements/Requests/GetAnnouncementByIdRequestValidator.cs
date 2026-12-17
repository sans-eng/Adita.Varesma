using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed class GetAnnouncementByIdRequestValidator : AbstractValidator<GetAnnouncementByIdRequest>
{
    #region Constructors

    public GetAnnouncementByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
