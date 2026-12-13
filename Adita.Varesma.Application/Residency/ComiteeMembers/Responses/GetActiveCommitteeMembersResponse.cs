using Adita.Varesma.Application.Residency.ComiteeMembers;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Responses;

public sealed record GetActiveCommitteeMembersResponse(
    IReadOnlyList<CommitteeMemberListItemDto> CommitteeMembers);