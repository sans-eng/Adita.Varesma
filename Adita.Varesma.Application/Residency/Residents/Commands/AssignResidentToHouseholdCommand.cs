using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed record AssignResidentToHouseholdCommand(
    Guid ResidentId,
    Guid HouseholdId,
    FamilyRole Role) : IRequest<Outcome<Unit, ResidentError>>;