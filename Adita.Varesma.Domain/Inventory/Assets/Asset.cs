using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Inventory.Assets
{
    public class Asset : Entity<Guid>
    {
        #region Constants

        public const int MaxCodeLength = 30;
        public const int MaxNameLength = 150;
        public const int MaxStorageLocationLength = 150;

        #endregion Constants

        #region Constructors

        public Asset(
            string code,
            string name,
            AssetCategory category,
            int totalQuantity,
            string? storageLocation = null,
            bool isBorrowable = true,
            string? photoPath = null) : base(Guid.CreateVersion7())
        {
            Validate(code, name, totalQuantity, storageLocation);

            Code = code.Trim().ToUpperInvariant();
            Name = name.Trim();
            Category = category;
            TotalQuantity = totalQuantity;
            AvailableQuantity = totalQuantity;
            DamagedQuantity = 0;
            StorageLocation = string.IsNullOrWhiteSpace(storageLocation) ? null : storageLocation.Trim();
            IsBorrowable = isBorrowable;
            PhotoPath = string.IsNullOrWhiteSpace(photoPath) ? null : photoPath.Trim();
        }

        private Asset() { }

        #endregion Constructors

        #region Public Properties

        public string Code { get; private set; } = null!;
        public string Name { get; private set; } = null!;
        public AssetCategory Category { get; private set; }
        public int TotalQuantity { get; private set; }
        public int AvailableQuantity { get; private set; }
        public int DamagedQuantity { get; private set; }
        public string? StorageLocation { get; private set; }
        public string? PhotoPath { get; private set; }
        public bool IsBorrowable { get; private set; }

        #endregion Public Properties

        #region Public Methods

        public void UpdateInfo(
            string name,
            AssetCategory category,
            string? storageLocation,
            bool isBorrowable,
            string? photoPath)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > MaxNameLength)
                throw new DomainException(string.Format(DomainMessages.AssetInvalidName, MaxNameLength), DomainExceptionCodes.AssetInvalidName);

            if (!string.IsNullOrWhiteSpace(storageLocation) && storageLocation.Trim().Length > MaxStorageLocationLength)
                throw new DomainException(string.Format(DomainMessages.AssetLocationTooLong, MaxStorageLocationLength), DomainExceptionCodes.AssetLocationTooLong);

            Name = name.Trim();
            Category = category;
            StorageLocation = string.IsNullOrWhiteSpace(storageLocation) ? null : storageLocation.Trim();
            IsBorrowable = isBorrowable;
            PhotoPath = string.IsNullOrWhiteSpace(photoPath) ? null : photoPath.Trim();
        }

        public void ReserveForLoan(int quantity)
        {
            if (!IsBorrowable)
                throw new DomainException(string.Format(DomainMessages.AssetNotBorrowable, Name), DomainExceptionCodes.AssetNotBorrowable);

            if (quantity <= 0)
                throw new DomainException(DomainMessages.AssetInvalidBorrowQuantity, DomainExceptionCodes.AssetInvalidQuantity);

            if (AvailableQuantity < quantity)
                throw new DomainException(string.Format(DomainMessages.AssetInsufficientStock, Name, AvailableQuantity), DomainExceptionCodes.AssetInsufficientStock);

            AvailableQuantity -= quantity;
        }

        public void ReturnFromLoan(int goodQuantity, int damagedQuantity)
        {
            if (goodQuantity < 0 || damagedQuantity < 0 || (goodQuantity + damagedQuantity) <= 0)
                throw new DomainException(DomainMessages.AssetInvalidReturnQty, DomainExceptionCodes.AssetInvalidReturnQty);

            AvailableQuantity += goodQuantity;
            DamagedQuantity += damagedQuantity;
        }

        public void MarkRepaired(int repairedQuantity)
        {
            if (repairedQuantity <= 0 || repairedQuantity > DamagedQuantity)
                throw new DomainException(DomainMessages.AssetInvalidRepairQty, DomainExceptionCodes.AssetInvalidRepairQty);

            DamagedQuantity -= repairedQuantity;
            AvailableQuantity += repairedQuantity;
        }

        public void WriteOffDamaged(int disposedQuantity)
        {
            if (disposedQuantity <= 0 || disposedQuantity > DamagedQuantity)
                throw new DomainException(DomainMessages.AssetInvalidWriteoffQty, DomainExceptionCodes.AssetInvalidWriteoffQty);

            DamagedQuantity -= disposedQuantity;
            TotalQuantity -= disposedQuantity;
        }

        #endregion Public Methods

        #region Private Methods

        private static void Validate(string code, string name, int totalQuantity, string? storageLocation)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Trim().Length > MaxCodeLength)
                throw new DomainException(string.Format(DomainMessages.AssetInvalidCode, MaxCodeLength), DomainExceptionCodes.AssetInvalidCode);

            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > MaxNameLength)
                throw new DomainException(string.Format(DomainMessages.AssetInvalidName, MaxNameLength), DomainExceptionCodes.AssetInvalidName);

            if (totalQuantity <= 0)
                throw new DomainException(DomainMessages.AssetInvalidTotalQuantity, DomainExceptionCodes.AssetInvalidQuantity);

            if (!string.IsNullOrWhiteSpace(storageLocation) && storageLocation.Trim().Length > MaxStorageLocationLength)
                throw new DomainException(string.Format(DomainMessages.AssetLocationTooLong, MaxStorageLocationLength), DomainExceptionCodes.AssetLocationTooLong);
        }

        #endregion Private Methods
    }
}
