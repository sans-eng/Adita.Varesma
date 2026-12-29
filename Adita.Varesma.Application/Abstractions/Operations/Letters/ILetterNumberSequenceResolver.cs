using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Abstractions.Operations.Letters
{
    public interface ILetterNumberSequenceResolver
    {
        #region Methods
        Task<int> ResolveNextSequenceAsync(LetterTypeInfo typeInfo, DateTime timeUtc, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
