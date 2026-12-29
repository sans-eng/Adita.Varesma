using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Organization;
using MediatR;

namespace Adita.Varesma.Application.Organization.Commands
{
    public sealed record CreateNeighborhoodProfileCommand(
         string RtRwCode,
         string NeighborhoodName,
         string SecretariatAddress,
         string? PhoneNumber,
         string? Email) : IRequest<Outcome<Unit, NeighborhoodProfileError>>;
}
