using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Residency
{
    public class Household : Entity<Guid>
    {
        #region Constructors
        private Household() { }
        public Household(string houseNumber, string familyCardNumber, OccupancyStatus occupancyStatus = OccupancyStatus.Permanent) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(houseNumber))
                throw new DomainException(DomainErrorMessages.HouseholdEmptyHouseNumber, DomainErrorCodes.HouseholdEmptyHouseNumber);

            if (string.IsNullOrWhiteSpace(familyCardNumber))
                throw new DomainException(DomainErrorMessages.HouseholdEmptyFamilyCardNumber, DomainErrorCodes.HouseholdEmptyFamilyCardNumber);

            HouseNumber = houseNumber.Trim();
            FamilyCardNumber = familyCardNumber.Trim();
            OccupancyStatus = occupancyStatus;
            IsActive = true;
        }

        public void UpdateInfo(string houseNumber, string familyCardNumber, OccupancyStatus occupancyStatus)
        {
            if (string.IsNullOrWhiteSpace(houseNumber))
                throw new DomainException(DomainErrorMessages.HouseholdEmptyHouseNumber, DomainErrorCodes.HouseholdEmptyHouseNumber);

            if (string.IsNullOrWhiteSpace(familyCardNumber))
                throw new DomainException(DomainErrorMessages.HouseholdEmptyFamilyCardNumber, DomainErrorCodes.HouseholdEmptyFamilyCardNumber);

            HouseNumber = houseNumber.Trim();
            FamilyCardNumber = familyCardNumber.Trim();
            OccupancyStatus = occupancyStatus;
        }
        #endregion Constructors

        #region Public properties
        public string HouseNumber { get; set; } = string.Empty;
        public string FamilyCardNumber { get; set; } = string.Empty;
        public OccupancyStatus OccupancyStatus { get; set; } = OccupancyStatus.Permanent;
        public bool IsActive { get; set; } = true;
        #endregion Public properties

        #region Public methods
        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;
        #endregion Public methods
    }
}
