using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Maintenances;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Expenses;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Maintenances;

namespace Adita.Varesma.Application.Inventory.Maintenances;

public sealed class AssetMaintenanceManager(
    IRepository<AssetMaintenance> maintenanceRepository,
    IRepository<Asset> assetRepository,
    IRepository<Expense> expenseRepository,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IAssetMaintenanceManager
{
    #region Private Fields

    private readonly IRepository<AssetMaintenance> _maintenanceRepository = maintenanceRepository;
    private readonly IRepository<Asset> _assetRepository = assetRepository;
    private readonly IRepository<Expense> _expenseRepository = expenseRepository;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, AssetMaintenanceError>> RecordAsync(
        Guid assetId,
        MaintenanceType type,
        int quantity,
        decimal cost,
        string description,
        DateOnly maintenanceDate,
        Guid? cashAccountIdForCost = null,
        CancellationToken cancellationToken = default)
    {
        var asset = await _assetRepository.GetByIdAsync(assetId, cancellationToken);
        if (asset is null)
            return new AssetMaintenanceAssetNotFoundError();

        if (type == MaintenanceType.Repair)
            asset.MarkRepaired(quantity);
        else
            asset.WriteOffDamaged(quantity);

        var maintenance = new AssetMaintenance(
            assetId,
            type,
            quantity,
            cost,
            description,
            maintenanceDate,
            _currentUser.UserId);

        _maintenanceRepository.Add(maintenance);

        if (cost > 0 && cashAccountIdForCost.HasValue)
        {
            _expenseRepository.Add(new Expense(
                cashAccountIdForCost.Value,
                "Perawatan Inventaris",
                $"Perawatan aset {asset.Name}: {description.Trim()}",
                cost,
                maintenanceDate,
                _currentUser.UserId));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return maintenance.Id;
    }

    #endregion Public Methods
}