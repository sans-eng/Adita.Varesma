using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Letters
{
    public sealed record LetterRejectedEvent(
        Guid LetterId,
        Guid ResidentId,
        LetterType Type,
        string Reason) : DomainEvent;
}
