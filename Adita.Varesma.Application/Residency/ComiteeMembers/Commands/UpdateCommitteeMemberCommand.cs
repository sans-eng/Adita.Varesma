using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed record UpdateCommitteeMemberCommand(
    Guid Id,
    string Position,
    string Period) : IRequest<Outcome<Unit, CommitteeError>>;