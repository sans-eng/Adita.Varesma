using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Letters
{
    public sealed record LetterSubmittedEvent(
        Guid LetterId,
        Guid ResidentId,
        LetterType Type) : DomainEvent;
}
