namespace Adita.Varesma.Application.Abstractions.Identity;

public sealed record UserAccountResult(
    bool Succeeded,
    Guid? UserId = null,
    IReadOnlyList<string>? Errors = null);