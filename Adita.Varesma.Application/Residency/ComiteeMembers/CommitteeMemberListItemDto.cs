namespace Adita.Varesma.Application.Residency.ComiteeMembers;

public sealed record CommitteeMemberListItemDto(
    Guid Id,
    Guid ResidentId,
    string ResidentFullName,
    string? PhoneNumber,
    string? HouseNumber,
    string Position,
    string Period,
    bool IsActive);