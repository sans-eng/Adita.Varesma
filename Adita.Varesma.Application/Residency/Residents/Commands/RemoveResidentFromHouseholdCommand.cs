using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed record RemoveResidentFromHouseholdCommand(
    Guid ResidentId) : IRequest<Outcome<Unit, ResidentError>>;