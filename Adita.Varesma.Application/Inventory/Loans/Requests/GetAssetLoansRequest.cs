using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed record GetAssetLoansRequest(
    AssetLoanQueryFilter Filter) : IRequest<Outcome<GetAssetLoansResponse>>;