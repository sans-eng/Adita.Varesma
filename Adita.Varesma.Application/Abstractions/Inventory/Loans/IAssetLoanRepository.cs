using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Abstractions.Inventory.Loans;

public interface IAssetLoanRepository : IRepository<AssetLoan>
{
    #region Methods

    Task<AssetLoan?> GetWithItemsByIdAsync(Guid id, CancellationToken cancellationToken = default);

    #endregion Methods
}