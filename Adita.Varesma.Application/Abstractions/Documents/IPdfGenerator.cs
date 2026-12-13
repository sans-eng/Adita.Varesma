namespace Adita.Varesma.Application.Abstractions.Documents;

public interface IPdfGenerator
{
    #region Methods

    Task<byte[]> GenerateFromHtmlAsync(
        string htmlContent,
        CancellationToken cancellationToken = default);

    #endregion Methods
}