using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Patrols;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Operations.Patrols
{
    public interface IPatrolManager
    {
        #region Methods
        Task<Outcome<Guid, PatrolError>> CreateScheduleAsync(
              DateOnly patrolDate,
              string groupName,
              IReadOnlyList<Guid> residentIds,
              string? notes = null,
              CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PatrolError>> AssignMemberAsync(Guid scheduleId, Guid residentId, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PatrolError>> RemoveMemberAsync(Guid scheduleId, Guid residentId, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PatrolError>> RecordAttendanceAsync(
            Guid scheduleId,
            Guid residentId,
            PatrolAttendanceStatus status,
            string? note = null,
            CancellationToken cancellationToken = default);

       Task<Outcome<Unit, PatrolError>> CompleteScheduleAsync(
            Guid scheduleId,
            string? reportNotes = null,
            CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
