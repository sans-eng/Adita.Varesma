namespace Adita.Varesma.Domain.Community.Announcements;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record AnnouncementError(string Code, string Message) : DomainError(Code, Message);

public sealed record AnnouncementEmptyContentError()
    : AnnouncementError(DomainErrorCodes.AnnouncementEmptyContent, DomainErrorMessages.AnnouncementEmptyContent);

public sealed record AnnouncementEmptyTitleError()
    : AnnouncementError(DomainErrorCodes.AnnouncementEmptyTitle, DomainErrorMessages.AnnouncementEmptyTitle);

public sealed record AnnouncementNotFoundError(Guid AnnouncementId)
    : AnnouncementError(DomainErrorCodes.AnnouncementNotFound, string.Format(DomainErrorMessages.AnnouncementNotFound, AnnouncementId));