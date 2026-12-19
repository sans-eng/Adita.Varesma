using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Operations.Patrols;

public class PatrolSchedule : AggregateRoot<Guid>
{
    #region Constants

    public const int MaxGroupNameLength = 100;

    #endregion Constants

    #region Private Fields

    private readonly List<PatrolMember> _members = [];

    #endregion Private Fields

    #region Constructors

    public PatrolSchedule(
        DateOnly patrolDate,
        string groupName,
        string? notes = null) : base(Guid.CreateVersion7())
    {
        if (string.IsNullOrWhiteSpace(groupName) || groupName.Trim().Length > MaxGroupNameLength)
            throw new DomainException(string.Format(DomainErrorMessages.PatrolInvalidGroup, MaxGroupNameLength), DomainErrorCodes.PatrolInvalidGroup);

        PatrolDate = patrolDate;
        GroupName = groupName.Trim();
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        IsCompleted = false;
    }

    private PatrolSchedule() { }

    #endregion Constructors

    #region Public Properties

    public DateOnly PatrolDate { get; private set; }
    public string GroupName { get; private set; } = null!;
    public string? Notes { get; private set; }
    public bool IsCompleted { get; private set; }
    public IReadOnlyCollection<PatrolMember> Members => _members.AsReadOnly();

    #endregion Public Properties

    #region Public Methods

    public void AssignMember(Guid residentId)
    {
        if (IsCompleted)
            throw new DomainException(DomainErrorMessages.PatrolAlreadyCompleted, DomainErrorCodes.PatrolAlreadyCompleted);

        if (_members.Any(m => m.ResidentId == residentId))
            throw new DomainException(DomainErrorMessages.PatrolDuplicateMember, DomainErrorCodes.PatrolDuplicateMember);

        _members.Add(new PatrolMember(Id, residentId));
    }

    public void RemoveMember(Guid residentId)
    {
        if (IsCompleted)
            throw new DomainException(DomainErrorMessages.PatrolAlreadyCompleted, DomainErrorCodes.PatrolAlreadyCompleted);

        var member = _members.FirstOrDefault(m => m.ResidentId == residentId)
            ?? throw new DomainException(DomainErrorMessages.PatrolMemberNotFound, DomainErrorCodes.PatrolMemberNotFound);

        _members.Remove(member);
    }

    public void RecordAttendance(Guid residentId, PatrolAttendanceStatus status, string? note = null)
    {
        var member = _members.FirstOrDefault(m => m.ResidentId == residentId)
            ?? throw new DomainException(DomainErrorMessages.PatrolMemberNotFound, DomainErrorCodes.PatrolMemberNotFound);

        member.UpdateAttendance(status, note);
    }

    public void Complete(string? reportNotes = null)
    {
        IsCompleted = true;
        if (!string.IsNullOrWhiteSpace(reportNotes))
            Notes = reportNotes.Trim();
    }

    #endregion Public Methods
}