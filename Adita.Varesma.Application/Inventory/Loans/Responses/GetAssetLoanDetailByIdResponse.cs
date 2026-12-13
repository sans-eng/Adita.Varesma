using Adita.Varesma.Application.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans.Responses;

public sealed record GetAssetLoanDetailByIdResponse(
    AssetLoanDetailDto? Loan);