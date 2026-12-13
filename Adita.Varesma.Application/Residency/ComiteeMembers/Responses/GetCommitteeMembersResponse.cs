using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Residency.ComiteeMembers;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Responses;

public sealed record GetCommitteeMembersResponse(
    PagedResult<CommitteeMemberListItemDto> Result);