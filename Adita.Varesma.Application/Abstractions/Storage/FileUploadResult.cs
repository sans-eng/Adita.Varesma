namespace Adita.Varesma.Application.Abstractions.Storage;

public sealed record FileUploadResult(
    string RelativePath,
    string FileName,
    string ContentType,
    long SizeBytes);