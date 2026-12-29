using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Operations.Complaints
{
    public class Complaint : AggregateRoot<Guid>
    {
        #region Constructors
        private Complaint() { }

        public Complaint(
            Guid residentId,
            ComplaintCategory category,
            string title,
            string description,
            string? locationNote = null,
            string? photoPath = null) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainErrorMessages.ComplaintEmptyTitle, DomainErrorCodes.ComplaintEmptyTitle);

            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException(DomainErrorMessages.ComplaintEmptyDescription, DomainErrorCodes.ComplaintEmptyDescription);

            ResidentId = residentId;
            Category = category;
            Title = title.Trim();
            Description = description.Trim();
            LocationNote = string.IsNullOrWhiteSpace(locationNote) ? null : locationNote.Trim();
            PhotoPath = string.IsNullOrWhiteSpace(photoPath) ? null : photoPath.Trim();
            Status = ComplaintStatus.Submitted;
            CreatedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new ComplaintSubmittedEvent(Id, ResidentId, Category, Title));
        }
        #endregion Constructors

        #region Public properties
        public Guid ResidentId { get; private set; }
        public ComplaintCategory Category { get; private set; }
        public string Title { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public string? LocationNote { get; private set; }
        public string? PhotoPath { get; private set; }
        public ComplaintStatus Status { get; private set; }
        public string? AdminResponse { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime? ResolvedAtUtc { get; private set; }
        #endregion Public properties

        #region Public methods
        public void MarkInProgress(string? response = null)
        {
            if (Status is ComplaintStatus.Resolved or ComplaintStatus.Rejected)
                throw new DomainException(DomainErrorMessages.ComplaintAlreadyClosed, DomainErrorCodes.ComplaintAlreadyClosed);

            Status = ComplaintStatus.InProgress;
            if (!string.IsNullOrWhiteSpace(response))
                AdminResponse = response.Trim();

            AddDomainEvent(new ComplaintInProgressEvent(Id, ResidentId, Title, AdminResponse));
        }

        public void Resolve(string resolutionNote)
        {
            if (string.IsNullOrWhiteSpace(resolutionNote))
                throw new DomainException(DomainErrorMessages.ComplaintEmptyResolution, DomainErrorCodes.ComplaintEmptyResolution);

            Status = ComplaintStatus.Resolved;
            AdminResponse = resolutionNote.Trim();
            ResolvedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new ComplaintResolvedEvent(Id, ResidentId, Title, AdminResponse));
        }

        public void Reject(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new DomainException(DomainErrorMessages.ComplaintEmptyRejection, DomainErrorCodes.ComplaintEmptyRejection);

            Status = ComplaintStatus.Rejected;
            AdminResponse = reason.Trim();
            ResolvedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new ComplaintRejectedEvent(Id, ResidentId, Title, AdminResponse));
        }
        #endregion Public methods
    }
}
