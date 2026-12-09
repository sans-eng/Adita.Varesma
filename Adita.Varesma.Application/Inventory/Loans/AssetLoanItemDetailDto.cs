namespace Adita.Varesma.Application.Inventory.Loans
{
    public sealed record AssetLoanItemDetailDto(
      Guid Id,
      Guid AssetId,
      string AssetCode,
      string AssetName,
      int RequestedQuantity,
      int ReturnedGoodQuantity,
      int ReturnedDamagedQuantity,
      string? ReturnConditionNote);
}
