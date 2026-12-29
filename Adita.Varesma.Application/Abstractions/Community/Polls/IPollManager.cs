using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Polls;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Community.Polls;
using Adita.Varesma.Domain.Resources;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adita.Varesma.Application.Abstractions.Community.Polls
{
    public interface IPollManager
    {
        #region Methods
        Task<Outcome<Guid, PollError>> CreateAsync(
            string question,
            DateTime closesAtUtc,
            IReadOnlyList<string> optionLabels,
            bool allowMultipleChoices = false,
            bool isAnonymous = false,
            string? description = null,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PollError>> AddOptionAsync(Guid pollId, string label, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PollError>> OpenAsync(Guid pollId, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PollError>> CloseAsync(Guid pollId, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, PollError>> CastVoteAsync(
            Guid pollId,
            IReadOnlyList<Guid> selectedOptionIds,
            CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
