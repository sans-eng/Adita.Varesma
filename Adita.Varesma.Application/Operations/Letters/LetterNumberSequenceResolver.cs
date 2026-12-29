using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters
{
    public sealed class LetterNumberSequenceResolver(ILetterQueryService letterQueryService) : ILetterNumberSequenceResolver
    {
        #region Private Fields
        private readonly ILetterQueryService _letterQueryService = letterQueryService;
        #endregion Private Fields

        #region Public methods
        public async Task<int> ResolveNextSequenceAsync(LetterTypeInfo typeInfo, DateTime timeUtc, CancellationToken cancellationToken = default)
        {
            return await _letterQueryService.CountApprovedInYearAsync(typeInfo.TemplateCode, timeUtc.Year, cancellationToken) + 1;
        }
        #endregion Public methods
    }
}
