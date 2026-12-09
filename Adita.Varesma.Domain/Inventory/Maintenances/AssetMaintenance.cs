using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adita.Varesma.Domain.Inventory.Maintenances
{
    public class AssetMaintenance : Entity<Guid>
    {
        #region Constructors
        private AssetMaintenance() { }

        public AssetMaintenance(
            Guid assetId,
            MaintenanceType type,
            int quantity,
            decimal cost,
            string description,
            DateOnly maintenanceDate,
            Guid recordedByUserId) : base(Guid.CreateVersion7())
        {
            if (quantity <= 0)
                throw new DomainException(DomainMessages.MaintenanceInvalidQty, DomainExceptionCodes.MaintenanceInvalidQty);

            if (cost < 0)
                throw new DomainException(DomainMessages.MaintenanceNegativeCost, DomainExceptionCodes.MaintenanceNegativeCost);

            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException(DomainMessages.MaintenanceEmptyDescription, DomainExceptionCodes.MaintenanceEmptyDescription);

            AssetId = assetId;
            Type = type;
            Quantity = quantity;
            Cost = cost;
            Description = description.Trim();
            MaintenanceDate = maintenanceDate;
            RecordedByUserId = recordedByUserId;
        }
        #endregion Constructors

        #region Public Properties
        public Guid AssetId { get; private set; }
        public MaintenanceType Type { get; private set; }
        public int Quantity { get; private set; }
        public decimal Cost { get; private set; }
        public string Description { get; private set; } = null!;
        public DateOnly MaintenanceDate { get; private set; }
        public Guid RecordedByUserId { get; private set; }
        #endregion Public Properties
    }
}
