using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed record RemoveResidentFromHouseholdCommand(
    Guid ResidentId) : IRequest;