using Adita.Varesma.Application.Residency.Households;
using Adita.Varesma.Application.Residency.Households.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed record GetHouseholdsRequest(
    HouseholdQueryFilter Filter) : IRequest<GetHouseholdsResponse>;