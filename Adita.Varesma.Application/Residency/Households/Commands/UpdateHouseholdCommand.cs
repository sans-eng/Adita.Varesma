using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed record UpdateHouseholdCommand(
    Guid Id,
    string HouseNumber,
    string FamilyCardNumber,
    OccupancyStatus OccupancyStatus) : IRequest<Outcome<Unit, HouseholdError>>;