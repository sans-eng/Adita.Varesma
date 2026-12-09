using Adita.Varesma.Domain.Operations.Patrols;

namespace Adita.Varesma.Application.Operations.Patrols
{
    public sealed record PatrolMemberDetailDto(
       Guid Id,
       Guid ResidentId,
       string ResidentName,
       string HouseNumber,
       PatrolAttendanceStatus AttendanceStatus,
       string? Note);
}
