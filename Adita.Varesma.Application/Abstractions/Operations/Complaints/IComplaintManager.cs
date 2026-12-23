using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Operations.Complaints
{
    public interface IComplaintManager
    {
        #region Methods
        Task<Outcome<Guid, ComplaintError>> SubmitAsync(
               ComplaintCategory category,
               string title,
               string description,
               string? locationNote = null,
               string? photoPath = null,
               CancellationToken cancellationToken = default);

        Task<Outcome<Unit, ComplaintError>> MarkInProgressAsync(Guid id, string? response = null, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, ComplaintError>> ResolveAsync(Guid id, string resolutionNote, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, ComplaintError>> RejectAsync(Guid id, string reason, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
