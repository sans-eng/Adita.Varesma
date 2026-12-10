using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Operations.Letters;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Abstractions.Operations.Letters;

public interface ILetterQueryService
{
    #region Methods

    Task<PagedResult<LetterListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        LetterStatus? status = null,
        Guid? residentId = null,
        CancellationToken cancellationToken = default);

    Task<LetterDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> CountApprovedInYearAsync(string templateCode, int year, CancellationToken cancellationToken = default);

    #endregion Methods
}