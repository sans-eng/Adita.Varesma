namespace Adita.Varesma.Application.Inventory.Maintenances
{
    public record AssetMaintenanceDetailDto(
        Guid AssetId,
        string Type,
        decimal Quantity,
        decimal Cost,
        DateTimeOffset Date,
        string Description);
}
