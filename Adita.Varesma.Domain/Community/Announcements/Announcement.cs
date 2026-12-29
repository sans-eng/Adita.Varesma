using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Community.Announcements
{
    public class Announcement : AggregateRoot<Guid>
    {
        #region Constructors
        private Announcement() { }

        public Announcement(
            string title,
            string content,
            AnnouncementCategory category,
            Guid publishedByUserId,
            bool isPinned = false,
            string? attachmentPath = null) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainErrorMessages.AnnouncementEmptyTitle, DomainErrorCodes.AnnouncementEmptyTitle);

            if (string.IsNullOrWhiteSpace(content))
                throw new DomainException(DomainErrorMessages.AnnouncementEmptyContent, DomainErrorCodes.AnnouncementEmptyContent);

            Title = title.Trim();
            Content = content.Trim();
            Category = category;
            PublishedByUserId = publishedByUserId;
            IsPinned = isPinned;
            AttachmentPath = string.IsNullOrWhiteSpace(attachmentPath) ? null : attachmentPath.Trim();
            PublishedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new AnnouncementPublishedEvent(Id, Title, Category, IsPinned, PublishedByUserId));
        }

        #endregion Constructors

        #region Public properties
        public string Title { get; private set; } = null!;
        public string Content { get; private set; } = null!;
        public AnnouncementCategory Category { get; private set; }
        public bool IsPinned { get; private set; }
        public string? AttachmentPath { get; private set; }
        public Guid PublishedByUserId { get; private set; }
        public DateTime PublishedAtUtc { get; private set; }
        #endregion Public properties

        #region Public methods
        public void Update(string title, string content, AnnouncementCategory category, bool isPinned, string? attachmentPath)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainErrorMessages.AnnouncementEmptyTitle, DomainErrorCodes.AnnouncementEmptyTitle);

            if (string.IsNullOrWhiteSpace(content))
                throw new DomainException(DomainErrorMessages.AnnouncementEmptyContent, DomainErrorCodes.AnnouncementEmptyContent);

            Title = title.Trim();
            Content = content.Trim();
            Category = category;
            IsPinned = isPinned;
            AttachmentPath = string.IsNullOrWhiteSpace(attachmentPath) ? null : attachmentPath.Trim();
        }
        public void TogglePin(bool isPinned) => IsPinned = isPinned;
        #endregion Public methods
    }
}
