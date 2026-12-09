using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters
{
    public sealed record LetterListItemDto(
      Guid Id,
      string? LetterNumber,
      LetterType Type,
      string TypeTitle,
      string ResidentName,
      string HouseNumber,
      string Purpose,
      LetterStatus Status,
      DateTime RequestedAtUtc,
      DateOnly? ValidUntil);
}
