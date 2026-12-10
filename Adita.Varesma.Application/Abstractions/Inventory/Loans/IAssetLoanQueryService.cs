using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Inventory.Loans;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Abstractions.Inventory.Loans;

public interface IAssetLoanQueryService
{
    #region Methods

    Task<PagedResult<AssetLoanListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        LoanStatus? status = null,
        Guid? borrowerResidentId = null,
        CancellationToken cancellationToken = default);

    Task<AssetLoanDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> CountLoansInYearAsync(int year, CancellationToken cancellationToken = default);

    #endregion Methods
}