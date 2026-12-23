using MediatR;
using Adita.Varesma.Application.Residency.Households.Responses;
using Adita.Varesma.Application.Common;
namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed record ExistsHouseholdByHouseNumberRequest(
    string HouseNumber,
    Guid? ExcludeId = null) : IRequest<Outcome<ExistsHouseholdByHouseNumberResponse>>;