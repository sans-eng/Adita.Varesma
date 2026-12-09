using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adita.Varesma.Domain.Community.Events
{
    public class CommunityEvent : Entity<Guid>
    {
        #region Constructors
        private CommunityEvent() { }

        public CommunityEvent(
            string title,
            string description,
            string location,
            DateTime startAtUtc,
            DateTime? endAtUtc,
            Guid createdByUserId) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainMessages.EventEmptyTitle, DomainExceptionCodes.EventEmptyTitle);

            if (string.IsNullOrWhiteSpace(location))
                throw new DomainException(DomainMessages.EventEmptyLocation, DomainExceptionCodes.EventEmptyLocation);

            if (endAtUtc.HasValue && endAtUtc.Value < startAtUtc)
                throw new DomainException(DomainMessages.EventInvalidDateRange, DomainExceptionCodes.EventInvalidDateRange);

            Title = title.Trim();
            Description = description?.Trim() ?? string.Empty;
            Location = location.Trim();
            StartAtUtc = startAtUtc;
            EndAtUtc = endAtUtc;
            CreatedByUserId = createdByUserId;
            IsCancelled = false;
        }
        #endregion Constructors

        #region Public properties
        public string Title { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public string Location { get; private set; } = null!;
        public DateTime StartAtUtc { get; private set; }
        public DateTime? EndAtUtc { get; private set; }
        public bool IsCancelled { get; private set; }
        public Guid CreatedByUserId { get; private set; }
        #endregion Public properties

        #region Public methods
        public void Reschedule(string location, DateTime startAtUtc, DateTime? endAtUtc)
        {
            if (IsCancelled)
                throw new DomainException(DomainMessages.EventAlreadyCancelled, DomainExceptionCodes.EventAlreadyCancelled);

            if (endAtUtc.HasValue && endAtUtc.Value < startAtUtc)
                throw new DomainException(DomainMessages.EventInvalidDateRange, DomainExceptionCodes.EventInvalidDateRange);

            Location = location.Trim();
            StartAtUtc = startAtUtc;
            EndAtUtc = endAtUtc;
        }

        public void Cancel() => IsCancelled = true;
        #endregion Public methods
    }
}
