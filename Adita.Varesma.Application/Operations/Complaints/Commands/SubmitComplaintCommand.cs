using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Complaints.Responses;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed record SubmitComplaintCommand(
    ComplaintCategory Category,
    string Title,
    string Description,
    string? LocationNote = null,
    string? PhotoPath = null) : IRequest<Outcome<SubmitComplaintResponse, ComplaintError>>;