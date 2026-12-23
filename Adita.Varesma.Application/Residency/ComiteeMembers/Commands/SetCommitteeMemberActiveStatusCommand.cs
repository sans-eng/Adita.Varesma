using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed record SetCommitteeMemberActiveStatusCommand(
    Guid Id,
    bool IsActive) : IRequest<Outcome<Unit, CommitteeError>>;