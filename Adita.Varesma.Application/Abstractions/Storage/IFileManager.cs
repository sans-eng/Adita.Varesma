namespace Adita.Varesma.Application.Abstractions.Storage;

public interface IFileManager
{
    #region Methods

    Task<FileUploadResult> SaveAsync(
        Stream content,
        string originalFileName,
        string contentType,
        string subFolder,
        CancellationToken cancellationToken = default);

    Task<Stream?> OpenReadAsync(
        string relativePath,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string relativePath,
        CancellationToken cancellationToken = default);

    #endregion Methods
}