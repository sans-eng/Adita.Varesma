using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Letters
{
    public sealed record LetterCanceledEvent(
        Guid LetterId,
        Guid ResidentId,
        LetterType Type) : DomainEvent;
}
