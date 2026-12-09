using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Community.Polls;

public interface IPollRepository : IRepository<Poll>
{
    #region Methods

    Task<Poll?> GetWithOptionsByIdAsync(Guid id, CancellationToken cancellationToken = default);

    #endregion Methods
}