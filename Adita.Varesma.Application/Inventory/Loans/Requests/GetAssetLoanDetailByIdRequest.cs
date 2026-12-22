using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed record GetAssetLoanDetailByIdRequest(
    Guid Id) : IRequest<Outcome<GetAssetLoanDetailByIdResponse>>;