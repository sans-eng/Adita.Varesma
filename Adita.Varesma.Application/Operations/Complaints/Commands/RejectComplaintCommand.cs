using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed record RejectComplaintCommand(
    Guid Id,
    string Reason) : IRequest<Outcome<Unit, ComplaintError>>;