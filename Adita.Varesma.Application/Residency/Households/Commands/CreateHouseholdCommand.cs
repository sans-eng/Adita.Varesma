using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Households.Responses;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed record CreateHouseholdCommand(
    string HouseNumber,
    string FamilyCardNumber,
    OccupancyStatus OccupancyStatus = OccupancyStatus.Permanent) : IRequest<Outcome<CreateHouseholdResponse, HouseholdError>>;