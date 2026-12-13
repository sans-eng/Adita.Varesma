using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters
{
    public sealed record LetterDetailDto(
      Guid Id,
      string? LetterNumber,
      LetterType Type,
      string TypeTitle,
      Guid ResidentId,
      string ResidentName,
      string ResidentNationalId,
      string HouseNumber,
      string Purpose,
      string Destination,
      string? AdditionalNotes,
      string? RenderedContent,
      LetterStatus Status,
      string? RejectionReason,
      DateTime RequestedAtUtc,
      DateTime? ApprovedAtUtc,
      DateOnly? ValidUntil);
}
