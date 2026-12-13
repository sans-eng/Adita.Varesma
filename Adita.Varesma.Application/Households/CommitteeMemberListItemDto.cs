namespace Adita.Varesma.Application.Households;

public sealed record CommitteeMemberListItemDto(
    Guid Id,
    Guid ResidentId,
    string ResidentFullName,
    string? PhoneNumber,
    string? HouseNumber,
    string Position,
    string Period,
    bool IsActive);