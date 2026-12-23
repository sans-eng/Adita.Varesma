using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed record GetActiveCommitteeMembersRequest(
    string? Period = null) : IRequest<Outcome<GetActiveCommitteeMembersResponse>>;