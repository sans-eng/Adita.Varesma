namespace Adita.Varesma.Domain.Operations.Letters;

public sealed record LetterTypeInfo(
 LetterType Type,
 LetterClassification Classification,
 string TemplateCode,
 string Title,
 string Description,
 string DefaultPurpose,
 string DefaultDestination,
 string DefaultNumberFormat);
