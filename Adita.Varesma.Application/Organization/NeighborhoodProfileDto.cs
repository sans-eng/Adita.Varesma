namespace Adita.Varesma.Application.Organization
{
    public sealed record NeighborhoodProfileDto(
        string Code,
        string Name,
        string SecretariatAddress,
        string? PhoneNumber,
        string? Email,
        string? LogoPath,
        string? StampPath,
        DateTime? ModifiedOnUtc);
}
