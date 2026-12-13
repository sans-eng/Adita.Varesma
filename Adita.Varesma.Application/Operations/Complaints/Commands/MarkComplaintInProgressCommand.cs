using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed record MarkComplaintInProgressCommand(
    Guid Id,
    string? Response = null) : IRequest;