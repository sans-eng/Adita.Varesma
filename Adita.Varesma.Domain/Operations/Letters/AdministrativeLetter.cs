using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Operations.Letters
{
    public class AdministrativeLetter : AggregateRoot<Guid>
    {
        #region Constants

        public const int MaxPurposeLength = 300;
        public const int MaxLetterNumberLength = 100;
        public const int MaxDestinationLength = 150;
        public const int DefaultValidityDays = 30;

        #endregion Constants

        #region Constructors

        public AdministrativeLetter(
            Guid residentId,
            LetterType type,
            string? purpose = null,
            string? destination = null,
            string? additionalNotes = null) : base(Guid.CreateVersion7())
        {
            if (residentId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.LetterInvalidResident, DomainErrorCodes.LetterInvalidResident);

            if (!Enum.IsDefined(type))
                throw new DomainException(DomainErrorMessages.LetterInvalidType, DomainErrorCodes.LetterInvalidType);

            var catalogInfo = LetterCatalog.GetInfo(type);

            var resolvedPurpose = string.IsNullOrWhiteSpace(purpose)
                ? catalogInfo.DefaultPurpose
                : purpose.Trim();

            if (resolvedPurpose.Length > MaxPurposeLength)
                throw new DomainException(string.Format(DomainErrorMessages.LetterPurposeTooLong, MaxPurposeLength), DomainErrorCodes.LetterPurposeTooLong);

            var resolvedDestination = string.IsNullOrWhiteSpace(destination)
                ? catalogInfo.DefaultDestination
                : destination.Trim();

            if (resolvedDestination.Length > MaxDestinationLength)
                throw new DomainException(string.Format(DomainErrorMessages.LetterDestinationTooLong, MaxDestinationLength), DomainErrorCodes.LetterDestinationTooLong);

            ResidentId = residentId;
            Type = type;
            Purpose = resolvedPurpose;
            Destination = resolvedDestination;
            AdditionalNotes = string.IsNullOrWhiteSpace(additionalNotes) ? null : additionalNotes.Trim();
            Status = LetterStatus.Requested;
            RequestedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new LetterSubmittedEvent(Id, ResidentId, Type));
        }

        private AdministrativeLetter() { }

        #endregion Constructors

        #region Public Properties

        public Guid ResidentId { get; private set; }
        public LetterType Type { get; private set; }
        public string? LetterNumber { get; private set; }
        public string Purpose { get; private set; } = string.Empty;
        public string Destination { get; private set; } = string.Empty;
        public string? AdditionalNotes { get; private set; }
        public string? RenderedContent { get; private set; }
        public LetterStatus Status { get; private set; }
        public string? RejectionReason { get; private set; }
        public DateOnly? ValidUntil { get; private set; }
        public DateTime RequestedAtUtc { get; private set; }
        public Guid? ApprovedByUserId { get; private set; }
        public DateTime? ApprovedAtUtc { get; private set; }

        #endregion Public Properties

        #region Public Methods

        public void Approve(
            string letterNumber,
            string renderedContent,
            Guid approverUserId,
            DateOnly? validUntil = null)
        {
            if (Status != LetterStatus.Requested)
                throw new DomainException(DomainErrorMessages.LetterInvalidStatus, DomainErrorCodes.LetterInvalidStatus);

            if (string.IsNullOrWhiteSpace(letterNumber))
                throw new DomainException(DomainErrorMessages.LetterEmptyNumber, DomainErrorCodes.LetterEmptyNumber);

            if (letterNumber.Trim().Length > MaxLetterNumberLength)
                throw new DomainException(string.Format(DomainErrorMessages.LetterNumberTooLong, MaxLetterNumberLength), DomainErrorCodes.LetterNumberTooLong);

            if (string.IsNullOrWhiteSpace(renderedContent))
                throw new DomainException(DomainErrorMessages.LetterEmptyRenderedContent, DomainErrorCodes.LetterEmptyRenderedContent);

            if (approverUserId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.LetterInvalidApprover, DomainErrorCodes.LetterInvalidApprover);

            var approvedDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var resolvedValidUntil = validUntil ?? approvedDate.AddDays(DefaultValidityDays);

            if (resolvedValidUntil < approvedDate)
                throw new DomainException(DomainErrorMessages.LetterInvalidValidityDate, DomainErrorCodes.LetterInvalidValidityDate);

            LetterNumber = letterNumber.Trim();
            RenderedContent = renderedContent;
            ValidUntil = resolvedValidUntil;
            Status = LetterStatus.Approved;
            ApprovedByUserId = approverUserId;
            ApprovedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new LetterApprovedEvent(Id, ResidentId, Type, LetterNumber, resolvedValidUntil));
        }

        public void Reject(string reason)
        {
            if (Status != LetterStatus.Requested)
                throw new DomainException(DomainErrorMessages.LetterInvalidStatus, DomainErrorCodes.LetterInvalidStatus);

            if (string.IsNullOrWhiteSpace(reason))
                throw new DomainException(DomainErrorMessages.LetterEmptyRejection, DomainErrorCodes.LetterEmptyRejection);

            Status = LetterStatus.Rejected;
            RejectionReason = reason.Trim();

            AddDomainEvent(new LetterRejectedEvent(Id, ResidentId, Type, RejectionReason));
        }

        public void Cancel()
        {
            if (Status != LetterStatus.Requested)
                throw new DomainException(DomainErrorMessages.LetterCannotCancel, DomainErrorCodes.LetterCannotCancel);

            Status = LetterStatus.Cancelled;

            AddDomainEvent(new LetterCanceledEvent(Id, ResidentId, Type));
        }

        #endregion Public Methods
    }
}
