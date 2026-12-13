namespace Adita.Varesma.Application.Operations.Letters.Responses;

public sealed record GetLetterDetailByIdResponse(
    LetterDetailDto? Letter);