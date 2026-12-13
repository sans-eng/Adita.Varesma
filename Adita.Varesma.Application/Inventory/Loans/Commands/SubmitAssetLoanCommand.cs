using Adita.Varesma.Application.Inventory.Loans;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record SubmitAssetLoanCommand(
    Guid BorrowerResidentId,
    string Purpose,
    DateOnly BorrowDate,
    DateOnly ExpectedReturnDate,
    IReadOnlyList<AssetLoanItemInput> Items) : IRequest<SubmitAssetLoanResponse>;