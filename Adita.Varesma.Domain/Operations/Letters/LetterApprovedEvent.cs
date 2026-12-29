using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Letters
{
    public sealed record LetterApprovedEvent(
        Guid LetterId,
        Guid ResidentId,
        LetterType Type,
        string LetterNumber,
        DateOnly ValidUntil) : DomainEvent;
}
