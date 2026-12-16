using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters;

public sealed record LetterQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? ResidentId = null,
    LetterStatus? Status = null,
    LetterType? Type = null,
    LetterClassification? Classification = null,
    DateTime? RequestedFromUtc = null,
    DateTime? RequestedToUtc = null,
    DateOnly? ValidUntilFrom = null,
    DateOnly? ValidUntilTo = null,
    bool? IsExpired = null,
    string? LetterNumber = null,
    string? Search = null) : IPaginatedFilter;