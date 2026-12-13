using Adita.Varesma.Application.Finance.Bills;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed record GetBillsRequest(
    BillQueryFilter Filter) : IRequest<GetBillsResponse>;