using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class RemovePatrolMemberCommandValidator : AbstractValidator<RemovePatrolMemberCommand>
{
    #region Constructors

    public RemovePatrolMemberCommandValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty().WithMessage("ID jadwal ronda wajib diisi.");

        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("ID warga wajib diisi.");
    }

    #endregion Constructors
}