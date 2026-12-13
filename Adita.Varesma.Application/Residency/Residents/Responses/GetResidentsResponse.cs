using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Residency.Residents.Responses;

public sealed record GetResidentsResponse(
    PagedResult<ResidentListItemDto> Result);