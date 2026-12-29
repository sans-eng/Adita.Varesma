using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Organization
{
    public abstract record NeighborhoodProfileError(string Code, string Message) : DomainError(Code, Message);

    public sealed record NeighborhoodProfileNotFoundError() : NeighborhoodProfileError(DomainErrorCodes.NeighborhoodProfileNotFound, DomainErrorMessages.NeighborhoodProfileNotFound);
    public sealed record NeighboorhoodAlreadyExistError() : NeighborhoodProfileError(DomainErrorCodes.NeighborhoodProfileAlreadyExist, DomainErrorMessages.NeighborhoodProfileAlreadyExist);
}
