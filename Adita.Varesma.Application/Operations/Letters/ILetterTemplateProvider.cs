namespace Adita.Varesma.Application.Operations.Letters;

public interface ILetterTemplateProvider
{
    #region Methods

    Task<string> RenderAsync(
        string templateCode,
        IReadOnlyDictionary<string, string> placeholders,
        CancellationToken cancellationToken = default);

    #endregion Methods
}