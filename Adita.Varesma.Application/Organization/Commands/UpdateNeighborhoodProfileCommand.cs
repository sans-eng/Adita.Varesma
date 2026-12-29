using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Organization;
using MediatR;

namespace Adita.Varesma.Application.Organization.Commands
{
    public sealed record UpdateNeighborhoodProfileCommand(
        string RtRwCode,
        string NeighborhoodName,
        string SecretariatAddress,
        string? PhoneNumber,
        string? Email) : ICommand<Outcome<Unit, NeighborhoodProfileError>>;
}
