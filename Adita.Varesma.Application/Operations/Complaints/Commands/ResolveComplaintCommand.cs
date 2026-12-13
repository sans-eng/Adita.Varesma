using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed record ResolveComplaintCommand(
    Guid Id,
    string ResolutionNote) : IRequest;