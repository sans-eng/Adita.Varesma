using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed record CreateCommitteeMemberCommand(
    Guid ResidentId,
    string Position,
    string Period) : IRequest<Outcome<CreateCommitteeMemberResponse, CommitteeError>>;