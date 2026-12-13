using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed record RejectComplaintCommand(
    Guid Id,
    string Reason) : IRequest;