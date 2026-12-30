using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Domain.Inventory.Loans;
using Microsoft.EntityFrameworkCore;

namespace Adita.Varesma.Infrastructure.Persistence.Repositories;

public sealed class AssetLoanRepository(AppDbContext context) : EfRepository<AssetLoan>(context), IAssetLoanRepository
{
    #region Public Methods

    public Task<AssetLoan?> GetWithItemsByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    #endregion Public Methods
}
