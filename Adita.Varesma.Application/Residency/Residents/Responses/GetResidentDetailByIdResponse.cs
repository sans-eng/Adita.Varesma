using Adita.Varesma.Application.Residency.Residents;

namespace Adita.Varesma.Application.Residency.Residents.Responses;

public sealed record GetResidentDetailByIdResponse(
    ResidentDetailDto? Resident);