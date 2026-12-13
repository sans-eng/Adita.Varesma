using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Operations.Letters.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Requests;

public sealed class CountApprovedLettersInYearRequestHandler(
    ILetterQueryService letterQueryService)
    : IRequestHandler<CountApprovedLettersInYearRequest, CountApprovedLettersInYearResponse>
{
    #region Private Fields

    private readonly ILetterQueryService _letterQueryService = letterQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<CountApprovedLettersInYearResponse> Handle(
        CountApprovedLettersInYearRequest request,
        CancellationToken cancellationToken)
    {
        var count = await _letterQueryService.CountApprovedInYearAsync(
            request.TemplateCode,
            request.Year,
            cancellationToken);

        return new CountApprovedLettersInYearResponse(count);
    }

    #endregion Public Methods
}