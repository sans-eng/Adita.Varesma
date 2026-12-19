using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;
using System.ComponentModel.DataAnnotations;

namespace Adita.Varesma.Domain.Residency
{
    public class Resident : Entity<Guid>
    {
        #region Constants

        public const int MaxFullNameLength = 150;

        #endregion Constants

        #region Constructors

        public Resident(
            string fullName,
            NationalId nik,
            FamilyRole role,
            Guid? householdId = null) : base(Guid.CreateVersion7())
        {
            ValidateName(fullName);

            FullName = fullName.Trim();
            NationalId = nik ?? throw new DomainException(DomainErrorMessages.ResidentEmptyNationalId, DomainErrorCodes.ResidentEmptyNationalId);
            Role = role;
            HouseholdId = householdId;
        }

        private Resident() { }

        #endregion Constructors

        #region Public properties
        public Guid? HouseholdId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public NationalId? NationalId { get; set; }
        public FamilyRole Role { get; set; }
        public string BirthPlace { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public Gender Gender { get; set; }
        public string Occupation { get; set; } = string.Empty;
        [Phone]
        public string? PhoneNumber { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public ResidentStatus Status { get; set; } = ResidentStatus.Active;
        public string? IdentityUserId { get; set; }

        #endregion Public properties
        #region Public Methods

        public void UpdateProfile(string fullName, NationalId nik)
        {
            ValidateName(fullName);

            FullName = fullName.Trim();
            NationalId = nik ?? throw new DomainException(DomainErrorMessages.ResidentEmptyNationalId, DomainErrorCodes.ResidentEmptyNationalId);
        }

        public void AssignToHousehold(Guid householdId, FamilyRole role)
        {
            if (householdId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.ResidentInvalidHousehold, DomainErrorCodes.ResidentInvalidHousehold);

            HouseholdId = householdId;
            Role = role;
        }

        public void RemoveFromHousehold()
        {
            HouseholdId = null;
        }

        #endregion Public Methods

        #region Private Methods

        private static void ValidateName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainException(DomainErrorMessages.ResidentEmptyName, DomainErrorCodes.ResidentEmptyName);

            if (fullName.Trim().Length > MaxFullNameLength)
                throw new DomainException(string.Format(DomainErrorMessages.ResidentNameTooLong, MaxFullNameLength), DomainErrorCodes.ResidentNameTooLong);
        }

        #endregion Private Methods
    }
}
