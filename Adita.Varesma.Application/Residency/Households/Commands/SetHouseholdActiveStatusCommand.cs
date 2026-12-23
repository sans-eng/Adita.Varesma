using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed record SetHouseholdActiveStatusCommand(
    Guid Id,
    bool IsActive) : IRequest<Outcome<Unit, HouseholdError>>;