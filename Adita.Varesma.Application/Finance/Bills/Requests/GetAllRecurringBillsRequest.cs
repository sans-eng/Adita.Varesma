using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed record GetAllRecurringBillsRequest(
    bool? IsActive = null) : IRequest<Outcome<GetAllRecurringBillsResponse>>;