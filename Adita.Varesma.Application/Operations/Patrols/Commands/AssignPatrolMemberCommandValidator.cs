using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class AssignPatrolMemberCommandValidator : AbstractValidator<AssignPatrolMemberCommand>
{
    #region Constructors

    public AssignPatrolMemberCommandValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty().WithMessage("ID jadwal ronda wajib diisi.");

        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("ID warga wajib diisi.");
    }

    #endregion Constructors
}