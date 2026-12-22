using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Assets;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Inventory.Assets
{
    public interface IAssetManager
    {
        #region Methods
        Task<Outcome<Guid, AssetError>> CreateAsync(
            string code,
            string name,
            AssetCategory category,
            int totalQuantity,
            string? storageLocation = null,
            bool isBorrowable = true,
            string? photoPath = null,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, AssetError>> UpdateInfoAsync(
            Guid id,
            string name,
            AssetCategory category,
            string? storageLocation,
            bool isBorrowable,
            string? photoPath,
            CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
