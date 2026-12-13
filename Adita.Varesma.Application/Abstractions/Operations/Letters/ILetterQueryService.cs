using Adita.Varesma.Application.Operations.Letters;

namespace Adita.Varesma.Application.Abstractions.Operations.Letters;

public interface ILetterQueryService
{
    #region Methods

    Task<PagedResult<LetterListItemDto>> GetPagedAsync(
        LetterQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<LetterDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<int> CountApprovedInYearAsync(
        string templateCode,
        int year,
        CancellationToken cancellationToken = default);

    #endregion Methods
}