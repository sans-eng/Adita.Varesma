using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Finance.Expenses;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Maintenances;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Inventory.Maintenances;

public sealed class AssetMaintenanceManager
{
    #region Private Fields

    private readonly IRepository<AssetMaintenance> _maintenanceRepository;
    private readonly IRepository<Asset> _assetRepository;
    private readonly IRepository<Expense> _expenseRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public AssetMaintenanceManager(
        IRepository<AssetMaintenance> maintenanceRepository,
        IRepository<Asset> assetRepository,
        IRepository<Expense> expenseRepository,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _maintenanceRepository = maintenanceRepository;
        _assetRepository = assetRepository;
        _expenseRepository = expenseRepository;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> RecordAsync(
        Guid assetId,
        MaintenanceType type,
        int quantity,
        decimal cost,
        string description,
        DateOnly maintenanceDate,
        Guid? cashAccountIdForCost = null,
        CancellationToken cancellationToken = default)
    {
        var asset = await _assetRepository.GetByIdAsync(assetId, cancellationToken)
            ?? throw new DomainException(DomainMessages.AssetDataNotFound, DomainExceptionCodes.AssetNotFound);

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