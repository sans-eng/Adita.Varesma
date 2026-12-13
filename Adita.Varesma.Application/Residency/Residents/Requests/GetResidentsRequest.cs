using Adita.Varesma.Application.Residency.Residents;
using Adita.Varesma.Application.Residency.Residents.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed record GetResidentsRequest(
    ResidentQueryFilter Filter) : IRequest<GetResidentsResponse>;