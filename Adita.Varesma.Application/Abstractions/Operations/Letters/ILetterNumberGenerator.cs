using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Abstractions.Operations.Letters
{
    public interface ILetterNumberGenerator
    {
        #region Methods
        Task<string> GenerateAsync(LetterTypeInfo typeInfo, string code, DateTime nowUtc, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
