using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed record UpdateResidentProfileCommand(
    Guid Id,
    string FullName,
    string NationalIdValue) : IRequest<Outcome<Unit, ResidentError>>;