using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Inventory.Loans
{
    public class AssetLoanItem : Entity<Guid>
    {
        #region Constructors
        private AssetLoanItem() { }

        internal AssetLoanItem(Guid assetLoanId, Guid assetId, int requestedQuantity) : base(Guid.CreateVersion7())
        {
            if (requestedQuantity <= 0)
                throw new DomainException(DomainMessages.LoanInvalidItemQty, DomainExceptionCodes.LoanInvalidItemQty);

            AssetLoanId = assetLoanId;
            AssetId = assetId;
            RequestedQuantity = requestedQuantity;
        }
        #endregion Constructors

        #region Public Properties
        public Guid AssetLoanId { get; private set; }
        public Guid AssetId { get; private set; }
        public int RequestedQuantity { get; private set; }
        public int ReturnedGoodQuantity { get; private set; }
        public int ReturnedDamagedQuantity { get; private set; }
        public string? ReturnConditionNote { get; private set; }
        #endregion Public Properties

        #region Internal Methods
        internal void RecordReturn(int goodQty, int damagedQty, string? note)
        {
            if (goodQty < 0 || damagedQty < 0 || (goodQty + damagedQty) != RequestedQuantity)
                throw new DomainException(DomainMessages.LoanMismatchReturnQty, DomainExceptionCodes.LoanMismatchReturnQty);

            ReturnedGoodQuantity = goodQty;
            ReturnedDamagedQuantity = damagedQty;
            ReturnConditionNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        }
        #endregion Internal Methods
    }
}
