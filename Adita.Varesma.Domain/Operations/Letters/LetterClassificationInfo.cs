namespace Adita.Varesma.Domain.Operations.Letters;

public sealed record LetterClassificationInfo(
  LetterClassification Classification,
  string Title,
  string Description,
  int ItemCount);
