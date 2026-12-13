using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed record SetCommitteeMemberActiveStatusCommand(
    Guid Id,
    bool IsActive) : IRequest;