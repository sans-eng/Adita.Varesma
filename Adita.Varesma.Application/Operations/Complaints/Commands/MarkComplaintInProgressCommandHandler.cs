using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class MarkComplaintInProgressCommandHandler(
    IComplaintManager complaintManager)
    : IRequestHandler<MarkComplaintInProgressCommand, Outcome<Unit, ComplaintError>>
{
    #region Private Fields

    private readonly IComplaintManager _complaintManager = complaintManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, ComplaintError>> Handle(
        MarkComplaintInProgressCommand request,
        CancellationToken cancellationToken)
    {
        return await _complaintManager.MarkInProgressAsync(
            request.Id,
            request.Response,
            cancellationToken);
    }

    #endregion Public Methods
}