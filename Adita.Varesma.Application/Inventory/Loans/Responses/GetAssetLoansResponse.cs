using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans.Responses;

public sealed record GetAssetLoansResponse(
    PagedResult<AssetLoanListItemDto> Result);