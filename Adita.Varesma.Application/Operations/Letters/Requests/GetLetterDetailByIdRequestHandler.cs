using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Letters.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Requests;

public sealed class GetLetterDetailByIdRequestHandler(
    ILetterQueryService letterQueryService)
    : IRequestHandler<GetLetterDetailByIdRequest, Outcome<GetLetterDetailByIdResponse>>
{
    #region Private Fields

    private readonly ILetterQueryService _letterQueryService = letterQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetLetterDetailByIdResponse>> Handle(
        GetLetterDetailByIdRequest request,
        CancellationToken cancellationToken)
    {
        var letter = await _letterQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        return new GetLetterDetailByIdResponse(letter);
    }

    #endregion Public Methods
}