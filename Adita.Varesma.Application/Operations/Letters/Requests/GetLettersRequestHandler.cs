using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Letters.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Requests;

public sealed class GetLettersRequestHandler(
    ILetterQueryService letterQueryService)
    : IRequestHandler<GetLettersRequest, Outcome<GetLettersResponse>>
{
    #region Private Fields

    private readonly ILetterQueryService _letterQueryService = letterQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetLettersResponse>> Handle(
        GetLettersRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _letterQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetLettersResponse(result);
    }

    #endregion Public Methods
}