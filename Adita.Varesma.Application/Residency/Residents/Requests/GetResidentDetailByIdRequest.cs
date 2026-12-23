using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Residents.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed record GetResidentDetailByIdRequest(
    Guid Id) : IRequest<Outcome<GetResidentDetailByIdResponse>>;