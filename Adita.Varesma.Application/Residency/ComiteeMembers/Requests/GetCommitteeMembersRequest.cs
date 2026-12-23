using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.ComiteeMembers;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed record GetCommitteeMembersRequest(
    CommitteeMemberQueryFilter Filter) : IRequest<Outcome<GetCommitteeMembersResponse>>;