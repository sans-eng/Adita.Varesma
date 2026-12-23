using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Residency.CommitteMembers
{
    public interface ICommitteeMemberManager
    {
        #region Methods

        Task<Outcome<Guid, CommitteeError>> CreateAsync(
            Guid residentId,
            string position,
            string period,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, CommitteeError>> SetActiveStatusAsync(
            Guid id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, CommitteeError>> UpdateAsync(
            Guid id,
            string position,
            string period,
            CancellationToken cancellationToken = default);

        #endregion Methods
    }
}
