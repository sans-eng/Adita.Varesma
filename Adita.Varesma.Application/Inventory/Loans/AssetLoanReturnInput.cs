namespace Adita.Varesma.Application.Inventory.Loans
{
    public sealed record AssetLoanReturnInput(
     Guid AssetId,
     int GoodQuantity,
     int DamagedQuantity,
     string? ConditionNote = null);
}
