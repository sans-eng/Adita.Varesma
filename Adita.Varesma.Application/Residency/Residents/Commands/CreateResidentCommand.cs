using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.Residents.Responses;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed record CreateResidentCommand(
    string FullName,
    string NationalIdValue,
    FamilyRole Role,
    Guid? HouseholdId = null) : IRequest<Outcome<CreateResidentResponse, ResidentError>>;