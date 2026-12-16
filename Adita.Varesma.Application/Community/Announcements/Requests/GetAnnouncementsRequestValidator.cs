using FluentValidation;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed class GetAnnouncementsRequestValidator : AbstractValidator<GetAnnouncementsRequest>
{
    #region Constructors

    public GetAnnouncementsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage("Filter pencarian wajib diisi.")
            .SetValidator(new AnnouncementQueryFilterValidator());
    }

    #endregion Constructors
}