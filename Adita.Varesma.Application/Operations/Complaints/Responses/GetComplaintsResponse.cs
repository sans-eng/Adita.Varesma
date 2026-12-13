using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints.Responses;

public sealed record GetComplaintsResponse(
    PagedResult<ComplaintListItemDto> Result);