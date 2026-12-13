using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed record CreateCommitteeMemberCommand(
    Guid ResidentId,
    string Position,
    string Period) : IRequest<CreateCommitteeMemberResponse>;