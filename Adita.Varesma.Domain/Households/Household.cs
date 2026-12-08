using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Households
{
    public class Household : Entity<Guid>
    {
        #region Constructors
        private Household() { }
        public Household(string houseNumber, string familyCardNumber, OccupancyStatus occupancyStatus = OccupancyStatus.Permanent)
        {
            if (string.IsNullOrWhiteSpace(houseNumber))
                throw new DomainException("Nomor rumah wajib diisi.", "HOUSEHOLD.EMPTY_HOUSE_NUMBER");

            if (string.IsNullOrWhiteSpace(familyCardNumber))
                throw new DomainException("Nomor KK wajib diisi.", "HOUSEHOLD.EMPTY_KK");

            HouseNumber = houseNumber.Trim();
            FamilyCardNumber = familyCardNumber.Trim();
            OccupancyStatus = occupancyStatus;
            IsActive = true;
        }

        public void UpdateInfo(string houseNumber, string familyCardNumber, OccupancyStatus occupancyStatus)
        {
            if (string.IsNullOrWhiteSpace(houseNumber))
                throw new DomainException("Nomor rumah wajib diisi.", "HOUSEHOLD.EMPTY_HOUSE_NUMBER");

            if (string.IsNullOrWhiteSpace(familyCardNumber))
                throw new DomainException("Nomor KK wajib diisi.", "HOUSEHOLD.EMPTY_KK");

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
