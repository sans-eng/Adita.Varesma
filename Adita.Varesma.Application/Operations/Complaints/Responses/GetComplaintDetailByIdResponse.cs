using Adita.Varesma.Application.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints.Responses;

public sealed record GetComplaintDetailByIdResponse(
    ComplaintDetailDto? Complaint);