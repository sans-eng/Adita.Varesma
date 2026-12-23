using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed record MarkComplaintInProgressCommand(
    Guid Id,
    string? Response = null) : IRequest<Outcome<Unit, ComplaintError>>;