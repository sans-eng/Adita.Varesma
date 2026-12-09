using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Operations.Patrols
{
    public class PatrolMember : Entity<Guid>
    {
        #region Constructors
        private PatrolMember() { }

        internal PatrolMember(Guid patrolScheduleId, Guid residentId) : base(Guid.CreateVersion7())
        {
            PatrolScheduleId = patrolScheduleId;
            ResidentId = residentId;
            AttendanceStatus = PatrolAttendanceStatus.Scheduled;
        }
        #endregion Constructors

        #region Public properties
        public Guid PatrolScheduleId { get; private set; }
        public Guid ResidentId { get; private set; }
        public PatrolAttendanceStatus AttendanceStatus { get; private set; }
        public string? Note { get; private set; }
        #endregion Public properties

        #region Internal methods
        internal void UpdateAttendance(PatrolAttendanceStatus status, string? note)
        {
            AttendanceStatus = status;
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        }
        #endregion Internal methods
    }
}
