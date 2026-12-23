using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Complaints.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Requests;

public sealed record GetComplaintsRequest(
    ComplaintQueryFilter Filter) : IRequest<Outcome<GetComplaintsResponse>>;