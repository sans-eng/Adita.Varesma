using MediatR;
using Adita.Varesma.Application.Residency.Households.Responses;
namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed record ExistsHouseholdByHouseNumberRequest(
    string HouseNumber,
    Guid? ExcludeId = null) : IRequest<ExistsHouseholdByHouseNumberResponse>;