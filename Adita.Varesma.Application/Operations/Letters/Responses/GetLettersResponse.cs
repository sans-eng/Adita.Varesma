using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Operations.Letters.Responses;

public sealed record GetLettersResponse(
    PagedResult<LetterListItemDto> Result);