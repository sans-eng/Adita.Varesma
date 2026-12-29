using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Organization;
using MediatR;

namespace Adita.Varesma.Application.Organization.Commands
{
    public sealed record UpdateNeighborhoodBrandingCommand(string? LogoPath, string? StampPath) : ICommand<Outcome<Unit, NeighborhoodProfileError>>;
}
