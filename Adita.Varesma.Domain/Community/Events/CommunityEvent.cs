using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adita.Varesma.Domain.Community.Events
{
    public class CommunityEvent : AggregateRoot<Guid>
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
                throw new DomainException(DomainErrorMessages.EventEmptyTitle, DomainErrorCodes.EventEmptyTitle);

            if (string.IsNullOrWhiteSpace(location))
                throw new DomainException(DomainErrorMessages.EventEmptyLocation, DomainErrorCodes.EventEmptyLocation);

            if (endAtUtc.HasValue && endAtUtc.Value < startAtUtc)
                throw new DomainException(DomainErrorMessages.EventInvalidDateRange, DomainErrorCodes.EventInvalidDateRange);

            Title = title.Trim();
            Description = description?.Trim() ?? string.Empty;
            Location = location.Trim();
            StartAtUtc = startAtUtc;
            EndAtUtc = endAtUtc;
            CreatedByUserId = createdByUserId;
            IsCancelled = false;

            AddDomainEvent(new CommunityEventCreatedEvent(Id, Title, Location, StartAtUtc, EndAtUtc, CreatedByUserId));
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
                throw new DomainException(DomainErrorMessages.EventAlreadyCancelled, DomainErrorCodes.EventAlreadyCancelled);

            if (endAtUtc.HasValue && endAtUtc.Value < startAtUtc)
                throw new DomainException(DomainErrorMessages.EventInvalidDateRange, DomainErrorCodes.EventInvalidDateRange);

            var previousLocation = Location;
            var previousStartAtUtc = StartAtUtc;

            Location = location.Trim();
            StartAtUtc = startAtUtc;
            EndAtUtc = endAtUtc;

            AddDomainEvent(new CommunityEventRescheduledEvent(Id, Title, previousLocation, previousStartAtUtc, Location, StartAtUtc, EndAtUtc));
        }

        public void Cancel()
        {
            if (IsCancelled)
                return;

            IsCancelled = true;

            AddDomainEvent(new CommunityEventCanceledEvent(Id, Title, StartAtUtc));
        }
        #endregion Public methods
    }
}
