using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed record ResolveComplaintCommand(
    Guid Id,
    string ResolutionNote) : IRequest<Outcome<Unit, ComplaintError>>;