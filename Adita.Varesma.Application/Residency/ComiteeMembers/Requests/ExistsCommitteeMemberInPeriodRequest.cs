using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed record ExistsCommitteeMemberInPeriodRequest(
    Guid ResidentId,
    string Period,
    Guid? ExcludeId = null) : IRequest<Outcome<ExistsCommitteeMemberInPeriodResponse>>;