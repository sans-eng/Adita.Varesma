using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record SubmitAssetLoanCommand(
    Guid BorrowerResidentId,
    string Purpose,
    DateOnly BorrowDate,
    DateOnly ExpectedReturnDate,
    IReadOnlyList<AssetLoanItemInput> Items) : IRequest<Outcome<SubmitAssetLoanResponse, AssetLoanError>>;