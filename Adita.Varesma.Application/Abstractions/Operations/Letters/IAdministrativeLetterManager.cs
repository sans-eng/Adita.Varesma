using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Operations.Letters
{
    public interface IAdministrativeLetterManager
    {
        #region Methods
        Task<Outcome<Guid, LetterError>> SubmitAsync(
           Guid residentId,
           LetterType type,
           string? purpose = null,
           string? destination = null,
           string? additionalNotes = null,
           CancellationToken cancellationToken = default);

        Task<Outcome<Unit, LetterError>> ApproveAsync(
            Guid letterId,
            string rtRwCode,
            string? customLetterNumber = null,
            DateOnly? validUntil = null,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, LetterError>> RejectAsync(Guid letterId, string reason, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, LetterError>> CancelAsync(Guid letterId, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
